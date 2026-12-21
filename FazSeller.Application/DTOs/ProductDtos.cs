
namespace FazSeller.Application.DTOs
{
    public record CreateProductRequest(long CompanyId, string Sku, string? Name);

    public record RenameProductRequest(string? Name);
    public record ChangeSkuRequest(string? Sku);

    public record ProductResponse(
    long Id,
    string Sku,
    string? Name,
    string? Description,
    decimal? Price,
    decimal? Cost,
    int Stock,
    string? ImageUrl,
    bool IsActive
    );
}