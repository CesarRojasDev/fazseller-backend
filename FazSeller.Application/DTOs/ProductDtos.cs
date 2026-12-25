namespace FazSeller.Application.DTOs
{
    public record UpdateProductRequest(
    string Name,
    string Sku,
    string? Description,
    decimal Price,
    decimal? Cost,
    string? ImageUrl,
    bool IsActive,
    long? CategoryId = null);   // sin valor, conserva la categoría actual

    // CategoryId es obligatorio. Sin Sku, se genera según la categoría.
    public record CreateProductRequest(
        string? Sku,
        string? Name,
        string? Description,
        decimal? Price,
        decimal? Cost,
        string? ImageUrl,
        int Stock = 0,
        bool IsActive = true,
        long? WarehouseId = null,
        long? CategoryId = null);

    public record RenameProductRequest(string? Name);
    public record ChangeSkuRequest(string? Sku);

    public record ProductStockResponse(long WarehouseId, string WarehouseName, int Quantity);

    public record ProductResponse(
        long Id,
        long CategoryId,
        string CategoryName,
        string Sku,
        string? Name,
        string? Description,
        decimal? Price,
        decimal? Cost,
        int Stock,
        string? ImageUrl,
        bool IsActive,
        List<ProductStockResponse>? Stocks = null);
}