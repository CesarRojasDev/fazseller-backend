using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Supplies
{
    public  interface ISupplierUseCases
    {
        Task<List<SupplierResponse>> GetAllAsync(long companyId, CancellationToken ct);
        Task<SupplierResponse> GetByIdAsync(long id, long companyId, CancellationToken ct);
        Task<SupplierResponse> CreateAsync(long companyId, SupplierRequest request, CancellationToken ct);
        Task<SupplierResponse> UpdateAsync(long id, long companyId, SupplierRequest request, CancellationToken ct);
        Task SetActiveAsync(long id, long companyId, bool isActive, CancellationToken ct);
        Task DeleteAsync(long id, long companyId, CancellationToken ct);
    }
}