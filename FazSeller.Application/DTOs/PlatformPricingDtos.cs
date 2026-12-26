namespace FazSeller.Application.DTOs
{
    // Porcentajes: 15 significa 15 %. En una categoría, lo vacío se toma de la regla general.
    public record SavePlatformPricingRuleRequest(decimal? CommissionPercent, decimal? MarginPercent);

    // Commission/MarginPercent: lo configurado. Effective*: lo que se aplica, con lo heredado.
    public record PlatformPricingRuleResponse(
        long? CategoryId,
        string? CategoryName,
        decimal? CommissionPercent,
        decimal? MarginPercent,
        decimal? EffectiveCommissionPercent,
        decimal? EffectiveMarginPercent);

    public record PlatformPricingRulesResponse(
        PlatformPricingRuleResponse? Default,
        List<PlatformPricingRuleResponse> Categories);

    // Issue explica por qué no se puede calcular el precio o la ganancia
    public record ListingPricingResponse(
        decimal? Price,
        decimal? SuggestedPrice,
        decimal? Cost,
        decimal FixedCost,
        decimal? CommissionPercent,
        decimal? CommissionAmount,
        decimal? MarginPercent,
        decimal? Profit,
        decimal? ProfitPercent,
        bool IsLoss,
        string? Issue);

    public record ListingPriceHistoryResponse(
        DateTime ChangedAt, decimal? PreviousPrice, decimal? NewPrice, string? Reason, string? ChangedByName);
}
