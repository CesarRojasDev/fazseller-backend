using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Auth
{
    public class AuthUseCase : IAuthUseCases
    {
        private const string FreePlanCode = "FREE";
        private const int MinPasswordLength = 8;

        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISkuRuleRepository _skuRuleRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthUseCase(
            IUserRepository userRepository,
            ICompanyRepository companyRepository,
            IPlanRepository planRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
            ISubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork,
            ICategoryRepository categoryRepository,
            ISkuRuleRepository skuRuleRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IRefreshTokenGenerator refreshTokenGenerator)
        {
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _planRepository = planRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
            _skuRuleRepository = skuRuleRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenGenerator = refreshTokenGenerator;
        }

        public async Task<MeResponse> GetMeAsync(long userId, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);
            if (user is null || !user.IsActive)
                throw new InvalidCredentialsException();

            var company = await _companyRepository.GetByIdAsync(user.CompanyId, ct);
            if (company is null || !company.IsActive)
                throw new InvalidCredentialsException();

            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(company.Id, ct);
            var plan = subscription?.Plan;

            return new MeResponse(
             user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString(),
             company.Id, company.Name,
             plan?.Code ?? "", plan?.Name ?? "", plan?.MaxProducts ?? 0,
             company.FiscalStatus.ToString(), company.CanInvoice);
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
                throw new ValidationException("El nombre y el apellido son obligatorios.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ValidationException("El correo electrónico es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < MinPasswordLength)
                throw new ValidationException($"La contraseña debe tener al menos {MinPasswordLength} caracteres.");

            var email = User.NormalizeEmail(request.Email);

            var existing = await _userRepository.GetByEmailAsync(email);
            if (existing is not null)
                throw new ConflictException($"El correo electrónico {email} ya está en uso.");

            var plan = await _planRepository.GetActiveByCodeAsync(FreePlanCode, ct)
                ?? throw new InvalidOperationException($"No existe el plan {FreePlanCode}. Revisa los datos iniciales.");

            var businessName = string.IsNullOrWhiteSpace(request.BusinessName)
                ? $"{request.FirstName} {request.LastName}".Trim()
                : request.BusinessName;

            var company = Company.Create(businessName, email: email);
            company.StartSubscription(plan);

            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = User.CreateOwner(
                company,
                request.FirstName,
                request.LastName,
                email,
                passwordHash);

            _companyRepository.Add(company);   // also inserts the subscription (navigation)
            _categoryRepository.Add(Category.CreateDefault(company));
            _skuRuleRepository.Add(SkuRule.CreateDefault(company));
            _userRepository.Add(user);

            var sessionId = Guid.NewGuid();
            var refreshToken = AddRefreshToken(user, sessionId);

            await _unitOfWork.SaveChangesAsync(ct);   // single transaction

            return BuildResponse(user, sessionId, refreshToken);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
                throw new InvalidCredentialsException();

            var user = await _userRepository.GetByEmailAsync(User.NormalizeEmail(request.Email));
            if (user is null || !user.IsActive)
                throw new InvalidCredentialsException();

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new InvalidCredentialsException();

            var company = await _companyRepository.GetByIdAsync(user.CompanyId, ct);
            if (company is null || !company.IsActive)
                throw new InvalidCredentialsException();

            user.UpdateLastLogin();
            _userRepository.Update(user);

            var sessionId = Guid.NewGuid();
            var refreshToken = AddRefreshToken(user, sessionId);
            await _unitOfWork.SaveChangesAsync(ct);

            await _refreshTokenRepository.DeleteExpiredAsync(user.Id, ct);

            return BuildResponse(user, sessionId, refreshToken);
        }

        public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default)
        {
            AuthResponse? response = null;

            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                var tokenHash = _refreshTokenGenerator.Hash(request.RefreshToken);
                await _unitOfWork.ExecuteInTransactionAsync(
                    async () => response = await RotateAsync(tokenHash, ct), ct);
            }

            // Se lanza fuera de la transacción para no deshacer la revocación de una sesión comprometida
            return response ?? throw new UnauthorizedAccessException("Tu sesión expiró. Inicia sesión de nuevo.");
        }

        public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return;

            var tokenHash = _refreshTokenGenerator.Hash(request.RefreshToken);

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var token = await _refreshTokenRepository.GetByHashForUpdateAsync(tokenHash, ct);
                if (token is not null)
                    await _refreshTokenRepository.RevokeSessionAsync(token.SessionId, ct);
            }, ct);
        }

        // Cambia el token por uno nuevo. Null si la sesión ya no es válida.
        private async Task<AuthResponse?> RotateAsync(string tokenHash, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var token = await _refreshTokenRepository.GetByHashForUpdateAsync(tokenHash, ct);
            if (token is null || !token.IsActive(now))
                return null;

            if (token.IsReused(now))
            {
                await _refreshTokenRepository.RevokeSessionAsync(token.SessionId, ct);
                return null;
            }

            var user = token.User;
            if (!user.IsActive)
                return null;

            var company = await _companyRepository.GetByIdAsync(user.CompanyId, ct);
            if (company is null || !company.IsActive)
                return null;

            token.MarkAsUsed(now);
            var refreshToken = AddRefreshToken(user, token.SessionId);
            await _unitOfWork.SaveChangesAsync(ct);

            // El JWT se arma con el rol y la empresa actuales de la base de datos
            return BuildResponse(user, token.SessionId, refreshToken);
        }

        private GeneratedRefreshToken AddRefreshToken(User user, Guid sessionId)
        {
            var generated = _refreshTokenGenerator.Generate();
            _refreshTokenRepository.Add(RefreshToken.Create(user, sessionId, generated.Hash, generated.ExpiresAt));
            return generated;
        }

        private AuthResponse BuildResponse(User user, Guid sessionId, GeneratedRefreshToken refreshToken)
        {
            var accessToken = _jwtTokenService.GenerateToken(user, sessionId);

            return new(
                accessToken.Token, user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString(),
                accessToken.ExpiresAt, refreshToken.Token, refreshToken.ExpiresAt);
        }
    }
}