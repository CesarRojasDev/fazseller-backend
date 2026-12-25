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
            ISkuRuleRepository skuRuleRepository)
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

            await _unitOfWork.SaveChangesAsync(ct);   // single transaction

            return BuildResponse(user);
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
            await _unitOfWork.SaveChangesAsync(ct);

            return BuildResponse(user);
        }

        private AuthResponse BuildResponse(User user) =>
            new(_jwtTokenService.GenerateToken(user), user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString());
    }
}