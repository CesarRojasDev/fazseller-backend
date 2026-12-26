using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Common
{
    // Condiciones para calcular el precio de un producto en una cuenta de plataforma.
    // Costos y precios incluyen IGV, igual que en compras y ventas.
    public sealed record PricingTerms(
        decimal? CommissionPercent,
        decimal? MarginPercent,
        decimal FixedCost,
        PriceRounding Rounding)
    {
        // precio = (costo + costo fijo) / (1 - comisión - margen). Null si falta algún dato.
        public decimal? SuggestPrice(decimal? cost)
        {
            if (cost is not > 0 || CommissionPercent is not { } commission || MarginPercent is not { } margin)
                return null;

            var divisor = 1 - (commission + margin) / 100;
            return divisor <= 0 ? null : RoundUp((Round(cost.Value) + FixedCost) / divisor);
        }

        public decimal? CommissionFor(decimal? price) =>
            price is { } value && CommissionPercent is { } commission ? Round(value * commission / 100) : null;

        // Lo que queda después de costo, costo fijo y comisión
        public decimal? ProfitFor(decimal? price, decimal? cost) =>
            cost is { } value && CommissionFor(price) is { } commission
                ? price!.Value - commission - Round(value) - FixedCost
                : null;

        private decimal RoundUp(decimal price)
        {
            price = Round(price);

            return Rounding switch
            {
                PriceRounding.WholeUnit => Math.Ceiling(price),
                PriceRounding.EndingIn90 => Math.Ceiling(price - 0.90m) + 0.90m,
                _ => price
            };
        }

        private static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
