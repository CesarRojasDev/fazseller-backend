namespace FazSeller.Application.DTOs
{
    public record CreateProductRequest(
        string Sku,
        string? Name,
        string? Description,
        decimal? Price,
        decimal? Cost,
        string? ImageUrl,
        int Stock = 0,
        bool IsActive = true);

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
        bool IsActive);
}