
namespace FazSeller.Application.DTOs
{
    public record ImportProductsRequest(long CompanyId, Stream File);

    public record ProductImportRowDto(
        int RowNumber,
        string Sku,
        string? Name,
        bool IsActive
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