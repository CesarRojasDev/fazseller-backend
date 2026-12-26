using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.PlatformPricing
{
    public interface IPlatformPricingRuleUseCases
    {
        Task<PlatformPricingRulesResponse> GetAllAsync(long platformAccountId, long companyId, CancellationToken ct = default);

        // Sin categoryId guarda la regla general. Recalcula las publicaciones automáticas de la cuenta.
        Task<PlatformPricingRulesResponse> SaveAsync(long platformAccountId, long? categoryId, long companyId,
            SavePlatformPricingRuleRequest request, CancellationToken ct = default);

        Task RemoveFromCategoryAsync(long platformAccountId, long categoryId, long companyId, CancellationToken ct = default);
    }
}
