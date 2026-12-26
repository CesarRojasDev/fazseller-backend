using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ICatalogRepository
    {
        Task<List<Catalog>> GetAllAsync(long companyId, CancellationToken ct = default);
        Task<Catalog?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default);
        Task<int> CountCategoriesAsync(long companyId, IReadOnlyCollection<long> ids, CancellationToken ct = default);
        Task<int> CountProductsAsync(long companyId, IReadOnlyCollection<long> ids, CancellationToken ct = default);

        // Productos activos que entran hoy en el catálogo, en su orden
        Task<List<Product>> GetProductsAsync(Catalog catalog, int take, CancellationToken ct = default);

        // Bloquea a la empresa hasta terminar la transacción, para que dos peticiones no superen el límite
        Task LockGenerationsAsync(long companyId, CancellationToken ct = default);
        Task<int> CountGenerationsAsync(long companyId, DateTime since, DateTime staleBefore, CancellationToken ct = default);
        Task<List<CatalogGeneration>> GetGenerationsAsync(long companyId, long catalogId, int take, CancellationToken ct = default);

        void Add(Catalog catalog);
        void Remove(Catalog catalog);
        void AddGeneration(CatalogGeneration generation);
    }
}
