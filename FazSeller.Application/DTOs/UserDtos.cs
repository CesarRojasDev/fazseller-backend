
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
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