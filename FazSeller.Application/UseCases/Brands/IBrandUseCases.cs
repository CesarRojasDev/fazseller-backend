using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Brands
{
    public interface IBrandUseCases
    {
        Task<List<BrandResponse>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<BrandResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<BrandResponse> CreateAsync(long companyId, CreateBrandRequest request, CancellationToken ct = default);
        Task<BrandResponse> UpdateAsync(long id, long companyId, UpdateBrandRequest request, CancellationToken ct = default);
        Task<BrandResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default);
        Task<BrandResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}
