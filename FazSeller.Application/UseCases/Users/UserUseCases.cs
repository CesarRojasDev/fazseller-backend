using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Users
{
    public class UserUseCases : IUserUseCases
    {
        private const int MinPasswordLength = 8;

        private readonly IUserRepository _userRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public UserUseCases(
            IUserRepository userRepository,
            ISubscriptionRepository subscriptionRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _subscriptionRepository = subscriptionRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        // NUEVO
        public async Task<UserResponse> CreateAsync(long companyId, CreateUserRequest request, CancellationToken ct = default)
        {
            if (!Enum.IsDefined(request.Role) || request.Role is UserRole.Owner or UserRole.PlatformAdmin)
                throw new ValidationException("No se puede asignar ese rol.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ValidationException("El correo es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < MinPasswordLength)
                throw new ValidationException($"La contraseña debe tener al menos {MinPasswordLength} caracteres.");

            var email = User.NormalizeEmail(request.Email);

            if (await _userRepository.GetByEmailAsync(email) is not null)
                throw new ConflictException("El correo ya está en uso.");

            await EnsureUserLimitAsync(companyId, ct);

            var user = User.Create(
                companyId,
                request.FirstName,
                request.LastName,
                email,
                _passwordHasher.Hash(request.Password),
                request.Role);

            _userRepository.Add(user);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(user);
        }

        public async Task<UserResponse> ChangeRoleAsync(long id, long? companyId, ChangeRoleRequest request, CancellationToken ct = default)
        {
            if (!Enum.IsDefined(request.Role) || request.Role is UserRole.Owner or UserRole.PlatformAdmin)
                throw new ValidationException("No se puede asignar ese rol.");

            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner: true, ct);

            if (user.Role is UserRole.Owner or UserRole.PlatformAdmin)
                throw new ValidationException("No se puede cambiar el rol de este usuario.");

            user.ChangeRole(request.Role);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(user);
        }

        public async Task ChangePasswordAsync(long userId, Guid? currentSessionId, ChangePasswordRequest request, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"El usuario con ID {userId} no fue encontrado.");

            if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
                throw new ValidationException("La contraseña actual es incorrecta.");

            if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < MinPasswordLength)
                throw new ValidationException($"La contraseña debe tener al menos {MinPasswordLength} caracteres.");

            user.ChangePassword(_passwordHasher.Hash(request.NewPassword));

            // Cierra las demás sesiones; la actual sigue abierta
            _userRepository.Update(user);
            await SaveAndRevokeSessionsAsync(user, currentSessionId, ct);
        }

        public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var users = await _userRepository.GetAllAsync(ct);
            return users.Select(MapToResponse).ToList();
        }

        public async Task<IReadOnlyList<UserResponse>> GetByCompanyAsync(long companyId, CancellationToken ct = default)
        {
            var users = await _userRepository.GetByCompanyIdAsync(companyId, ct);
            return users.Select(MapToResponse).ToList();
        }

        public async Task<UserResponse> UpdateAsync(long id, long? companyId, bool canEditOwner, UpdateUserRequest request, CancellationToken ct = default)
        {
            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner, ct);

            user.UpdateProfile(request.FirstName, request.LastName);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(user);
        }

        public async Task DeactivateAsync(long id, long? companyId, bool canEditOwner, long currentUserId, CancellationToken ct = default)
        {
            if (id == currentUserId)
                throw new ValidationException("No puedes desactivar tu propia cuenta.");

            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner, ct);

            user.Deactivate();

            _userRepository.Update(user);
            await SaveAndRevokeSessionsAsync(user, exceptSessionId: null, ct);
        }

        public async Task ActivateAsync(long id, long? companyId, bool canEditOwner, CancellationToken ct = default)
        {
            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner, ct);

            if (!user.IsActive && user.Role != UserRole.PlatformAdmin)
                await EnsureUserLimitAsync(user.CompanyId, ct);

            user.Activate();

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        // Guardar primero bloquea al usuario: una renovación simultánea espera y encuentra su token revocado
        private Task SaveAndRevokeSessionsAsync(User user, Guid? exceptSessionId, CancellationToken ct) =>
            _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _unitOfWork.SaveChangesAsync(ct);
                await _refreshTokenRepository.RevokeAllAsync(user.Id, exceptSessionId, ct);
            }, ct);

        private async Task EnsureUserLimitAsync(long companyId, CancellationToken ct)
        {
            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct)
                ?? throw new ConflictException("La empresa no tiene una suscripción activa.");

            var users = await _userRepository.GetByCompanyIdAsync(companyId, ct);

            if (users.Count(u => u.IsActive) >= subscription.Plan.MaxUsers)
                throw new ConflictException("Alcanzaste el límite de usuarios de tu plan.");
        }

        private async Task<User> GetUserOrThrowAsync(long id, long? companyId, bool canEditOwner, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(id, ct);

            // Un usuario de otra empresa se trata como inexistente
            if (user is null || (companyId.HasValue && user.CompanyId != companyId))
                throw new NotFoundException($"El usuario con ID {id} no fue encontrado.");

            if (user.Role == UserRole.Owner && !canEditOwner)
                throw new ValidationException("No puedes modificar al propietario.");

            return user;
        }

        private static UserResponse MapToResponse(User user) => new(
            user.Id,
            user.CompanyId,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Role,
            user.IsActive,
            user.LastLoginAt);
    }
}