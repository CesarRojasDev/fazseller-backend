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
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public UserUseCases(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserResponse> ChangeRoleAsync(long id, long? companyId, ChangeRoleRequest request, CancellationToken ct = default)
        {
            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner: true, ct);

            user.ChangeRole(request.Role);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(user);
        }
        public async Task ChangePasswordAsync(long userId, ChangePasswordRequest request)
        {
            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new NotFoundException($"El usuario con ID {userId} no fue encontrado.");

            if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
                throw new ValidationException("La contraseña actual es incorrecta.");

            var newHash = _passwordHasher.Hash(request.NewPassword);
            user.ChangePassword(newHash);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var users = await _userRepository.GetAllAsync(ct);

            return users
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<IReadOnlyList<UserResponse>> GetByCompanyAsync(long companyId, CancellationToken ct = default)
        {
            var users = await _userRepository.GetByCompanyIdAsync(companyId, ct);

            return users
                .Select(MapToResponse)
                .ToList();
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
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long? companyId, bool canEditOwner, CancellationToken ct = default)
        {
            var user = await GetUserOrThrowAsync(id, companyId, canEditOwner, ct);

            user.Activate();

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);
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

        private static UserResponse MapToResponse(User user)
        {
            return new UserResponse(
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
}