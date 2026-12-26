using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.PlatformPricing
{
    // Mantiene al día el precio automático y el stock de las publicaciones.
    // No guarda: quien lo llama hace el SaveChanges junto con su propia operación.
    public interface IListingPricingService
    {
        Task<PricingRuleBook> GetRulesAsync(
            long companyId, IEnumerable<long> platformAccountIds, CancellationToken ct = default);

        // Después de cambiar el costo, la categoría o el stock de los productos
        Task RefreshByProductsAsync(
            long companyId, IEnumerable<long> productIds, string reason, CancellationToken ct = default);

        // Después de cambiar las reglas o la configuración de la cuenta
        Task RefreshByAccountAsync(
            long companyId, long platformAccountId, string reason, CancellationToken ct = default);

        // Después de cambiar el almacén principal: lo usan las cuentas sin almacén propio
        Task RefreshByDefaultWarehouseAsync(long companyId, CancellationToken ct = default);

        // Publicaciones con tracking, con su producto (y stock) y su cuenta cargados
        Task RefreshAsync(
            long companyId, IReadOnlyCollection<ProductPlatform> listings, string reason, CancellationToken ct = default);

        void RecordPriceChanges(
            long companyId, IEnumerable<(ProductPlatform Listing, decimal? PreviousPrice)> changes, string reason);
    }
}
