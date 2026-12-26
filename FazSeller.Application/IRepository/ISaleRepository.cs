using FazSeller.Application.DTOs;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ISaleRepository
    {
        Task<Dictionary<long, string>> GetUserNamesAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default);
        
        // Venta completa (ítems + producto, pagos y comprobantes), con tracking
        Task<Sale?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);

        Task<PagedResponse<Sale>> GetAllAsync(long companyId, SaleFilterRequest filter, CancellationToken ct = default);

        // Productos CON tracking: a estos se les descuenta o repone stock
        Task<List<Product>> GetProductsForUpdateAsync(
            long companyId, IReadOnlyCollection<long> productIds, CancellationToken ct = default);

        // Último correlativo emitido de una serie (0 si no hay ninguno)
        Task<int> GetLastCorrelativeAsync(long companyId, string series, CancellationToken ct = default);

        Task<bool> SaleExistsAsync(long companyId, long saleId, CancellationToken ct = default);

        // Las ventas anuladas no cuentan: su orden se puede registrar otra vez
        Task<bool> PlatformOrderExistsAsync(
            long companyId, long platformAccountId, string orderNumber, CancellationToken ct = default);

        void Add(Sale sale);
        void AddStockMovement(StockMovement movement);
    }
}