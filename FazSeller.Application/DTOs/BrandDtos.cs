namespace FazSeller.Application.DTOs
{
    // Sin Code, se genera a partir del nombre
    public record CreateBrandRequest(string Name, string? Code = null);

    // Sin Code, conserva el actual
    public record UpdateBrandRequest(string Name, string? Code = null);

    public record BrandResponse(long Id, string Name, string Code, bool IsActive);
}
