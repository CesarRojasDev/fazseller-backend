
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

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