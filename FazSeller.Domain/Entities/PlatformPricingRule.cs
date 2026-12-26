using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    // Comisión y margen de una cuenta de plataforma. Sin CategoryId es la regla general.
    // Lo que una categoría deja vacío se toma de la regla general.
    public class PlatformPricingRule : AuditableEntity
    {
        public long CompanyId { get; private set; }
        public long PlatformAccountId { get; private set; }
        public long? CategoryId { get; private set; }
        public decimal? CommissionPercent { get; private set; }
        public decimal? MarginPercent { get; private set; }   // sobre el precio de venta
        public Company Company { get; private set; } = null!;
        public PlatformAccount PlatformAccount { get; private set; } = null!;
        public Category? Category { get; private set; }

        private PlatformPricingRule() { }

        public static PlatformPricingRule Create(long companyId, long platformAccountId, long? categoryId,
            decimal? commissionPercent, decimal? marginPercent)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (platformAccountId <= 0) throw new ArgumentException("La cuenta de plataforma es inválida.");
            if (categoryId is <= 0) throw new ArgumentException("La categoría es inválida.");

            var rule = new PlatformPricingRule
            {
                CompanyId = companyId,
                PlatformAccountId = platformAccountId,
                CategoryId = categoryId
            };
            rule.Configure(commissionPercent, marginPercent);
            rule.UpdatedAt = null;
            return rule;
        }

        public void Configure(decimal? commissionPercent, decimal? marginPercent)
        {
            if (commissionPercent is null && marginPercent is null)
                throw new ArgumentException("Indica la comisión, el margen o ambos.");
            if (commissionPercent is < 0 or >= 100)
                throw new ArgumentException("La comisión debe estar entre 0 y 99.99 %.");
            if (marginPercent is < 0 or >= 100)
                throw new ArgumentException("El margen debe estar entre 0 y 99.99 %.");

            CommissionPercent = Round(commissionPercent);
            MarginPercent = Round(marginPercent);
            EnsureSum(CommissionPercent, MarginPercent);
            UpdatedAt = DateTime.UtcNow;
        }

        // Valida la regla ya combinada con la general
        public static void EnsureSum(decimal? commissionPercent, decimal? marginPercent)
        {
            if ((commissionPercent ?? 0) + (marginPercent ?? 0) >= 100)
                throw new ArgumentException("La comisión y el margen deben sumar menos de 100 %.");
        }

        private static decimal? Round(decimal? value) =>
            value is { } v ? Math.Round(v, 2, MidpointRounding.AwayFromZero) : null;
    }
}
