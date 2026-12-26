using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Categories
{
    public interface ICategoryUseCases
    {
        Task<List<CategoryResponse>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<CategoryResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<CategoryResponse> CreateAsync(long companyId, CreateCategoryRequest request, CancellationToken ct = default);
        Task<CategoryResponse> UpdateAsync(long id, long companyId, UpdateCategoryRequest request, CancellationToken ct = default);
        Task<CategoryResponse> SaveAttributesAsync(long id, long companyId, SaveCategoryAttributesRequest request, CancellationToken ct = default);
        Task<CategoryResponse> AddAttributeOptionAsync(long id, long companyId, string key, AddAttributeOptionRequest request, CancellationToken ct = default);
        Task<CategoryResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default);
        Task<CategoryResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}
