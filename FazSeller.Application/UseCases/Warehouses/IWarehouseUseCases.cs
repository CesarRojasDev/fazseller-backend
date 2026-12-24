using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Warehouses
{
    public interface IWarehouseUseCases
    {
        Task<List<WarehouseResponse>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<WarehouseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<WarehouseResponse> CreateAsync(long companyId, CreateWarehouseRequest request, CancellationToken ct = default);
        Task<WarehouseResponse> UpdateAsync(long id, long companyId, UpdateWarehouseRequest request, CancellationToken ct = default);
        Task<WarehouseResponse> SetDefaultAsync(long id, long companyId, CancellationToken ct = default);
        Task<WarehouseResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default);
        Task<WarehouseResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}