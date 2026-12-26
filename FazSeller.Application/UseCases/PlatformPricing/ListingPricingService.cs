using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.PlatformPricing
{
    public class ListingPricingService : IListingPricingService
    {
        private readonly IProductPlatformRepository _productPlatformRepository;
        private readonly IPlatformPricingRuleRepository _pricingRuleRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IExecutionRepository _executionRepository;

        public ListingPricingService(
            IProductPlatformRepository productPlatformRepository,
            IPlatformPricingRuleRepository pricingRuleRepository,
            IWarehouseRepository warehouseRepository,
            IExecutionRepository executionRepository)
        {
            _productPlatformRepository = productPlatformRepository;
            _pricingRuleRepository = pricingRuleRepository;
            _warehouseRepository = warehouseRepository;
            _executionRepository = executionRepository;
        }

        public async Task<PricingRuleBook> GetRulesAsync(
            long companyId, IEnumerable<long> platformAccountIds, CancellationToken ct = default) =>
            new(await _pricingRuleRepository.GetByAccountsAsync(
                companyId, platformAccountIds.Distinct().ToList(), ct));

        public async Task RefreshByProductsAsync(
            long companyId, IEnumerable<long> productIds, string reason, CancellationToken ct = default) =>
            await RefreshAsync(
                companyId,
                await _productPlatformRepository.GetActiveForRefreshAsync(
                    companyId, productIds: productIds.Distinct().ToList(), ct: ct),
                reason, ct);

        public async Task RefreshByAccountAsync(
            long companyId, long platformAccountId, string reason, CancellationToken ct = default) =>
            await RefreshAsync(
                companyId,
                await _productPlatformRepository.GetActiveForRefreshAsync(
                    companyId, platformAccountId: platformAccountId, ct: ct),
                reason, ct);

        public async Task RefreshByDefaultWarehouseAsync(long companyId, CancellationToken ct = default) =>
            await RefreshAsync(
                companyId,
                await _productPlatformRepository.GetActiveForRefreshAsync(
                    companyId, onlyDefaultWarehouse: true, ct: ct),
                "Cambió el almacén principal", ct);

        public async Task RefreshAsync(
            long companyId, IReadOnlyCollection<ProductPlatform> listings, string reason, CancellationToken ct = default)
        {
            if (listings.Count == 0) return;

            var rules = await GetRulesAsync(companyId, listings.Select(l => l.PlatformAccountId), ct);

            var defaultWarehouseId = listings.Any(l => l.PlatformAccount.WarehouseId is null)
                ? (await _warehouseRepository.GetDefaultAsync(companyId, ct))?.Id
                : null;

            var changes = new List<(ProductPlatform Listing, decimal? PreviousPrice)>();

            foreach (var listing in listings)
            {
                var previousPrice = listing.CurrentPrice;

                // Si falta el costo o la regla, conserva el último precio
                if (listing.PriceMode == ListingPriceMode.Automatic
                    && rules.Resolve(listing.PlatformAccount, listing.Product.CategoryId)
                        .SuggestPrice(listing.Product.Cost) is { } price)
                    listing.UpdatePrice(price);

                var warehouseId = listing.PlatformAccount.WarehouseId ?? defaultWarehouseId;
                listing.RefreshStock(
                    listing.Product.Stocks.FirstOrDefault(s => s.WarehouseId == warehouseId)?.Quantity ?? 0);

                changes.Add((listing, previousPrice));
            }

            RecordPriceChanges(companyId, changes, reason);
        }

        public void RecordPriceChanges(
            long companyId, IEnumerable<(ProductPlatform Listing, decimal? PreviousPrice)> changes, string reason)
        {
            foreach (var account in changes
                .Where(c => c.Listing.CurrentPrice != c.PreviousPrice)
                .GroupBy(c => c.Listing.PlatformAccountId))
                _executionRepository.Add(
                    Execution.RecordPriceChanges(companyId, account.Key, reason, account.ToList()));
        }
    }
}
