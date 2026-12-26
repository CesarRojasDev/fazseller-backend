
using System.Security.Claims;
using FazSeller.Application.Interfaces;
using FazSeller.Domain.Enums;

namespace FazSeller.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

        public long UserId
        {
            get
            {
                // "sub" se mapea automáticamente a ClaimTypes.NameIdentifier por el handler de JWT.
                var value = Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? Principal?.FindFirst("sub")?.Value;

                if (string.IsNullOrEmpty(value) || !long.TryParse(value, out var id))
                    throw new UnauthorizedAccessException("No se pudo determinar el usuario autenticado.");

                return id;
            }
        }

        public long CompanyId
        {
            get
            {
                var value = Principal?.FindFirst("companyId")?.Value;

                if (string.IsNullOrEmpty(value) || !long.TryParse(value, out var id))
                    throw new UnauthorizedAccessException("No se pudo determinar la empresa del usuario autenticado.");

                return id;
            }
        }

        public UserRole Role
        {
            get
            {
                var value = Principal?.FindFirst(ClaimTypes.Role)?.Value;

                if (string.IsNullOrEmpty(value) || !Enum.TryParse<UserRole>(value, out var role))
                    throw new UnauthorizedAccessException("No se pudo determinar el rol del usuario autenticado.");

                return role;
            }
        }

        public Guid? SessionId =>
            Guid.TryParse(Principal?.FindFirst("sessionId")?.Value, out var id) ? id : null;
    }
}