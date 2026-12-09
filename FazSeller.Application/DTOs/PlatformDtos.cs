
namespace FazSeller.Application.DTOs
{
    public record CreatePlatformRequest(
                string Code,
                string Name
            );

    public record UpdatePlatformRequest(
        string Name
    );

    public record PlatformResponse(
        long Id,
        string Code,
        string Name,
        bool IsActive
    );
}