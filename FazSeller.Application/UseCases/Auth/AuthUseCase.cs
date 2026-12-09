using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Auth
{
    public class AuthUseCase : IAuthUseCases
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUnitOfWork _unitOfWork;

        public AuthUseCase(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
            _unitOfWork = unitOfWork;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing is not null)
                throw new ConflictException($"El correo electrónico {request.Email} ya está en uso.");

            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = new User(
                request.CompanyId,
                request.FirstName,
                request.LastName,
                request.Email,
                passwordHash,
                UserRole.Operator
            );

            _userRepository.Add(user);
            await _unitOfWork.SaveChangesAsync();
            return BuildResponse(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user is null || !user.IsActive)
                throw new InvalidCredentialsException();

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new InvalidCredentialsException();

            user.UpdateLastLogin();
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return BuildResponse(user);
        }

        private AuthResponse BuildResponse(User user) =>
            new(_jwtTokenService.GenerateToken(user), user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString());
    }
}