
namespace FazSeller.Application.DTOs
{
    public record ImportProductsRequest(long CompanyId, Stream File);

    public record ProductImportRowDto(
        int RowNumber,
        string? Sku,        // sin SKU, se genera según la categoría
        string? Name,
        bool IsActive,
        string? Category,   // sin categoría, va a la principal
        string? Brand       // sin marca, el producto existente conserva la suya
    );

    public record ProductImportErrorDto(int RowNumber, string Message);

    public record ImportProductsResponse(
        int TotalRows,
        int Created,
        int Updated,
        int Skipped,
        List<ProductImportErrorDto> Errors
    );

    public record ProductImportTemplateFile(
    byte[] Content,
    string FileName,
    string ContentType
);
}