
namespace FazSeller.Application.DTOs
{
    public record ImportProductPlatformsRequest(long CompanyId, long PlatformAccountId, Stream File);

    public record ProductPlatformImportRowDto(
        int RowNumber,
        string Sku,
        string? PlatformSku,
        decimal? Price,
        int? Stock,
        bool? IsActive,
        string? ParseError
    );

    public record ImportProductPlatformsResponse(
        int TotalRows,
        int Created,
        int Updated,
        int Skipped,
        List<ProductImportErrorDto> Errors
    );
}