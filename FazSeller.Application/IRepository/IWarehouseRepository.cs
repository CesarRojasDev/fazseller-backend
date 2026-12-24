using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IWarehouseRepository
    {
        Task<List<Warehouse>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<Warehouse?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<Warehouse?> GetDefaultAsync(long companyId, CancellationToken ct = default);
        Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default);
        void Add(Warehouse warehouse);
    }
}