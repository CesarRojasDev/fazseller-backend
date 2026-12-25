using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    // Lo que no se envía conserva su valor actual (o el de la empresa, si la categoría aún no tiene regla)
    public record SaveSkuRuleRequest(
        SkuFormat? Format = null,
        string? Prefix = null,
        string? Separator = null,
        int? Digits = null,
        int? NextNumber = null);

    // UsesCompanyDefault: la categoría no tiene regla propia y usa la de la empresa
    public record SkuRuleResponse(
        long? CategoryId,
        bool UsesCompanyDefault,
        string Format,
        string? Prefix,
        string Separator,
        int Digits,
        int NextNumber,
        string NextSku);

    // Correlativo encontrado en los productos de la empresa para un prefijo
    public record DetectedSkuSequenceResponse(
        bool Found,
        string Prefix,
        string? LastSku = null,
        string? Separator = null,
        int? Digits = null,
        int? NextNumber = null);

    public record NextSkuResponse(string Sku);
}
