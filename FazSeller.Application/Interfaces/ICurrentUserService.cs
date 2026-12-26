
using FazSeller.Domain.Enums;

namespace FazSeller.Application.Interfaces
{
    public interface ICurrentUserService
    {
        long UserId { get; }
        long CompanyId { get; }
        UserRole Role { get; }

        // Null en los tokens emitidos antes de que existieran las sesiones
        Guid? SessionId { get; }
    }
}