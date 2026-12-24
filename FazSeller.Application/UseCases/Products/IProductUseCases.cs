
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Products
{
    public interface IProductUseCases
    {
        Task<PagedResponse<ProductResponse>> GetAllAsync(long companyId, ProductFilterRequest filter, CancellationToken ct = default);
        Task<IReadOnlyList<ProductResponse>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        Task<ProductResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<ProductResponse> CreateAsync(long companyId, CreateProductRequest request, CancellationToken ct = default);
        Task<ProductResponse> UpdateAsync(long id, long companyId, UpdateProductRequest request, CancellationToken ct = default);
        Task<ProductResponse> RenameAsync(long id, long companyId, RenameProductRequest request, CancellationToken ct = default);
        Task<ProductResponse> ChangeSkuAsync(long id, long companyId, ChangeSkuRequest request, CancellationToken ct = default);
        Task DeactivateAsync(long id, long companyId, CancellationToken ct = default);
        Task ActivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}