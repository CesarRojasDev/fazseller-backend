using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Catalogs
{
    public interface ICatalogUseCases
    {
        Task<List<CatalogTemplateResponse>> GetTemplatesAsync(long companyId, CancellationToken ct = default);
        Task<CatalogUsageResponse> GetUsageAsync(long companyId, CancellationToken ct = default);
        Task<List<CatalogResponse>> GetAllAsync(long companyId, CancellationToken ct = default);
        Task<CatalogResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<List<CatalogGenerationResponse>> GetGenerationsAsync(long id, long companyId, CancellationToken ct = default);
        Task<CatalogResponse> CreateAsync(long companyId, SaveCatalogRequest request, CancellationToken ct = default);
        Task<CatalogResponse> UpdateAsync(long id, long companyId, SaveCatalogRequest request, CancellationToken ct = default);
        Task DeleteAsync(long id, long companyId, CancellationToken ct = default);
        Task<CatalogFileResponse> GenerateAsync(long id, long companyId, long userId, CancellationToken ct = default);
    }
}
