using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record ChangeRoleRequest(UserRole Role);
    public record CreateUserRequest(string FirstName, string LastName, string Email, string Password, UserRole Role);
    public record UpdateUserRequest(string FirstName, string LastName, bool IsActive);
    public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

    public record UserResponse(
        long Id,
        long? CompanyId,
        string FirstName,
        string LastName,
        string Email,
        UserRole Role,
        bool IsActive,
        DateTime? LastLoginAt
    );
}