using FazSeller.Domain.Common;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.PlatformPricing
{
    // Reglas de una o más cuentas, ya cargadas, para resolver qué se aplica a cada producto
    public class PricingRuleBook
    {
        private readonly Dictionary<(long AccountId, long? CategoryId), PlatformPricingRule> _rules;

        public PricingRuleBook(IEnumerable<PlatformPricingRule> rules) =>
            _rules = rules.ToDictionary(r => (r.PlatformAccountId, r.CategoryId));

        public PricingTerms Resolve(PlatformAccount account, long categoryId)
        {
            var category = _rules.GetValueOrDefault((account.Id, categoryId));
            var general = _rules.GetValueOrDefault((account.Id, null));

            return new PricingTerms(
                category?.CommissionPercent ?? general?.CommissionPercent,
                category?.MarginPercent ?? general?.MarginPercent,
                account.FixedCost,
                account.PriceRounding);
        }
    }
}
