using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Skus
{
    public interface ISkuRuleUseCases
    {
        Task<SkuRuleResponse> GetDefaultAsync(long companyId, CancellationToken ct = default);
        Task<SkuRuleResponse> UpdateDefaultAsync(long companyId, SaveSkuRuleRequest request, CancellationToken ct = default);
        Task<SkuRuleResponse> GetByCategoryAsync(long categoryId, long companyId, CancellationToken ct = default);
        Task<SkuRuleResponse> SaveForCategoryAsync(long categoryId, long companyId, SaveSkuRuleRequest request, CancellationToken ct = default);
        Task RemoveFromCategoryAsync(long categoryId, long companyId, CancellationToken ct = default);
        Task<DetectedSkuSequenceResponse> DetectSequenceAsync(long companyId, string? prefix, CancellationToken ct = default);
        Task<NextSkuResponse> GetNextSkuAsync(long companyId, long categoryId, string? productName, CancellationToken ct = default);
    }
}
