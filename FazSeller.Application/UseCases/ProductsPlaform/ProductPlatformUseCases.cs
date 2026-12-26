
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Domain.Common;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.ProductsPlaform
{
    public class ProductPlatformUseCases : IProductPlatformUseCases
    {
        private readonly IProductPlatformRepository _productPlatformRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExecutionRepository _executionRepository;
        private readonly IListingPricingService _listingPricing;

        public ProductPlatformUseCases(
            IProductPlatformRepository productPlatformRepository,
            IProductRepository productRepository,
            IPlatformAccountRepository platformAccountRepository,
            IUnitOfWork unitOfWork,
            IExecutionRepository executionRepository,
            IListingPricingService listingPricing)
        {
            _productPlatformRepository = productPlatformRepository;
            _productRepository = productRepository;
            _platformAccountRepository = platformAccountRepository;
            _unitOfWork = unitOfWork;
            _executionRepository = executionRepository;
            _listingPricing = listingPricing;
        }

        public async Task<PagedResponse<ProductPlatformResponse>> GetAllAsync(long companyId, ProductPlatformFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _productPlatformRepository.GetAllAsync(companyId, filter, ct);

            var items = await MapToResponsesAsync(paged.Items, companyId, ct);

            return new PagedResponse<ProductPlatformResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetByProductIdAsync(long productId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetByProductIdAsync(productId, companyId, ct);
            return await MapToResponsesAsync(items, companyId, ct);
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetByPlatformAccountIdAsync(long platformAccountId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetByPlatformAccountIdAsync(platformAccountId, companyId, ct);
            return await MapToResponsesAsync(items, companyId, ct);
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetPendingSyncAsync(long platformAccountId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetPendingSyncAsync(platformAccountId, companyId, ct);
            return await MapToResponsesAsync(items, companyId, ct);
        }

        public async Task<ProductPlatformResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);
            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> CreateAsync(long companyId, CreateProductPlatformRequest request, CancellationToken ct = default)
        {
            // Ambos deben pertenecer a la empresa del usuario
            var product = await _productRepository.GetByIdAsync(request.ProductId, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {request.ProductId} no fue encontrado.");

            var platformAccount = await _platformAccountRepository.GetByIdAsync(request.PlatformAccountId, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {request.PlatformAccountId} no fue encontrada.");

            var exists = await _productPlatformRepository.ExistsAsync(product.Id, platformAccount.Id, ct);
            if (exists)
                throw new ConflictException(
                    $"El producto '{product.Sku}' ya está asociado a esta cuenta de plataforma.");

            var productPlatform = ProductPlatform.Create(
                product.Id,
                platformAccount.Id,
                request.PlatformSku,
                request.CurrentPrice,
                request.StockLimit,
                request.ListingUrl);

            _productPlatformRepository.Add(productPlatform);

            const string reason = "Publicación creada";
            _listingPricing.RecordPriceChanges(companyId, [(productPlatform, null)], reason);
            await _listingPricing.RefreshAsync(companyId, [productPlatform], reason, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> ChangePlatformSkuAsync(long id, long companyId, ChangePlatformSkuRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.ChangePlatformSku(request.PlatformSku);

            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> UpdatePriceAsync(long id, long companyId, UpdatePriceRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            var previousPrice = productPlatform.CurrentPrice;
            productPlatform.SetFixedPrice(request.Price);

            _listingPricing.RecordPriceChanges(companyId, [(productPlatform, previousPrice)], "Precio fijo");
            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> UseAutomaticPriceAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.UseAutomaticPrice();

            var pricing = (await MapToResponseAsync(productPlatform, companyId, ct)).Pricing;
            if (pricing.SuggestedPrice is null)
                throw new ConflictException($"No se puede calcular el precio. {pricing.Issue}");

            await _listingPricing.RefreshAsync(companyId, [productPlatform], "Precio automático", ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> ChangeStockLimitAsync(long id, long companyId, UpdateStockLimitRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.ChangeStockLimit(request.StockLimit);

            await _listingPricing.RefreshAsync(companyId, [productPlatform], "Cambió el tope de stock", ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ProductPlatformResponse> ChangeListingUrlAsync(long id, long companyId, ChangeListingUrlRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.ChangeListingUrl(request.ListingUrl);
            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task<ListingPricingResponse> PreviewPriceAsync(
            long productId, long platformAccountId, decimal? price, long companyId, CancellationToken ct = default)
        {
            if (price < 0) throw new ArgumentException("El precio no puede ser negativo.");

            var product = await _productRepository.GetByIdAsync(productId, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {productId} no fue encontrado.");

            var account = await _platformAccountRepository.GetByIdAsync(platformAccountId, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {platformAccountId} no fue encontrada.");

            var terms = (await _listingPricing.GetRulesAsync(companyId, [account.Id], ct))
                .Resolve(account, product.CategoryId);

            return MapPricing(terms, product.Cost, price ?? terms.SuggestPrice(product.Cost), isAutomatic: price is null);
        }

        public async Task<IReadOnlyList<ListingPriceHistoryResponse>> GetPriceHistoryAsync(
            long id, long companyId, CancellationToken ct = default)
        {
            await GetOrThrowAsync(id, companyId, ct);
            return await _executionRepository.GetPriceHistoryAsync(id, companyId, ct);
        }

        public async Task<ProductPlatformResponse> MarkAsSyncedAsync(long id, long companyId, MarkAsSyncedRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.MarkAsSynced(request.SentPrice, request.SentStock);

            await _unitOfWork.SaveChangesAsync(ct);

            return await MapToResponseAsync(productPlatform, companyId, ct);
        }

        public async Task MarkAsErrorAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.MarkAsError();

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.Deactivate();

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.Activate();

            // Mientras estuvo inactiva no se recalculó
            await _listingPricing.RefreshAsync(companyId, [productPlatform], "Publicación reactivada", ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<ProductPlatform> GetOrThrowAsync(long id, long companyId, CancellationToken ct) =>
            await _productPlatformRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La relación producto-plataforma con ID {id} no fue encontrada.");

        private async Task<ProductPlatformResponse> MapToResponseAsync(
            ProductPlatform productPlatform, long companyId, CancellationToken ct) =>
            (await MapToResponsesAsync([productPlatform], companyId, ct))[0];

        private async Task<List<ProductPlatformResponse>> MapToResponsesAsync(
            IReadOnlyList<ProductPlatform> items, long companyId, CancellationToken ct)
        {
            if (items.Count == 0) return [];

            var rules = await _listingPricing.GetRulesAsync(companyId, items.Select(i => i.PlatformAccountId), ct);

            return items
                .Select(i => MapToResponse(i, rules.Resolve(i.PlatformAccount, i.Product.CategoryId)))
                .ToList();
        }

        private static ProductPlatformResponse MapToResponse(ProductPlatform productPlatform, PricingTerms terms)
        {
            return new ProductPlatformResponse(
                productPlatform.Id,
                productPlatform.ProductId,
                productPlatform.PlatformAccountId,
                productPlatform.PlatformSku,
                productPlatform.CurrentPrice,
                productPlatform.CurrentStock,
                productPlatform.SentPrice,
                productPlatform.SentStock,
                productPlatform.Status,
                productPlatform.IsActive,
                productPlatform.HasPendingChanges,
                productPlatform.LastUpdatedAt,
                productPlatform.ListingUrl,
                productPlatform.PriceMode,
                productPlatform.StockLimit,
                MapPricing(terms, productPlatform.Product.Cost, productPlatform.CurrentPrice,
                    productPlatform.PriceMode == ListingPriceMode.Automatic));
        }

        private static ListingPricingResponse MapPricing(
            PricingTerms terms, decimal? cost, decimal? price, bool isAutomatic)
        {
            var profit = terms.ProfitFor(price, cost);

            var issue = cost is not > 0 ? "El producto no tiene costo registrado."
                : terms.CommissionPercent is null ? "Falta configurar la comisión de la cuenta."
                : isAutomatic && terms.MarginPercent is null ? "Falta configurar el margen de la cuenta o de la categoría."
                : null;

            return new ListingPricingResponse(
                price,
                terms.SuggestPrice(cost),
                cost,
                terms.FixedCost,
                terms.CommissionPercent,
                terms.CommissionFor(price),
                terms.MarginPercent,
                profit,
                profit is { } value && price > 0
                    ? Math.Round(value * 100 / price.Value, 2, MidpointRounding.AwayFromZero)
                    : null,
                IsLoss: profit < 0,
                issue);
        }
    }
}
