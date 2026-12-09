
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.ProductsPlaform
{
    public class ProductPlatformUseCases : IProductPlatformUseCases
    {
        private readonly IProductPlatformRepository _productPlatformRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductPlatformUseCases(
            IProductPlatformRepository productPlatformRepository,
            IProductRepository productRepository,
            IPlatformAccountRepository platformAccountRepository,
            IUnitOfWork unitOfWork)
        {
            _productPlatformRepository = productPlatformRepository;
            _productRepository = productRepository;
            _platformAccountRepository = platformAccountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<ProductPlatformResponse>> GetAllAsync(long companyId, ProductPlatformFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _productPlatformRepository.GetAllAsync(companyId, filter, ct);

            var items = paged.Items.Select(MapToResponse).ToList();

            return new PagedResponse<ProductPlatformResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetByProductIdAsync(long productId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetByProductIdAsync(productId, companyId, ct);
            return items.Select(MapToResponse).ToList();
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetByPlatformAccountIdAsync(long platformAccountId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetByPlatformAccountIdAsync(platformAccountId, companyId, ct);
            return items.Select(MapToResponse).ToList();
        }

        public async Task<IReadOnlyList<ProductPlatformResponse>> GetPendingSyncAsync(long platformAccountId, long companyId, CancellationToken ct = default)
        {
            var items = await _productPlatformRepository.GetPendingSyncAsync(platformAccountId, companyId, ct);
            return items.Select(MapToResponse).ToList();
        }

        public async Task<ProductPlatformResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);
            return MapToResponse(productPlatform);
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
                request.CurrentStock);

            _productPlatformRepository.Add(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            var created = await _productPlatformRepository.GetByIdAsync(productPlatform.Id, companyId, ct);
            return MapToResponse(created!);
        }

        public async Task<ProductPlatformResponse> ChangePlatformSkuAsync(long id, long companyId, ChangePlatformSkuRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.ChangePlatformSku(request.PlatformSku);

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(productPlatform);
        }

        public async Task<ProductPlatformResponse> UpdatePriceAsync(long id, long companyId, UpdatePriceRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.UpdatePrice(request.Price);

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(productPlatform);
        }

        public async Task<ProductPlatformResponse> UpdateStockAsync(long id, long companyId, UpdateStockRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.UpdateStock(request.Stock);

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(productPlatform);
        }

        public async Task<ProductPlatformResponse> UpdatePriceAndStockAsync(long id, long companyId, UpdatePriceAndStockRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.UpdatePriceAndStock(request.Price, request.Stock);

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(productPlatform);
        }

        public async Task<ProductPlatformResponse> MarkAsSyncedAsync(long id, long companyId, MarkAsSyncedRequest request, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.MarkAsSynced(request.SentPrice, request.SentStock);

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(productPlatform);
        }

        public async Task MarkAsErrorAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.MarkAsError();

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.Deactivate();

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var productPlatform = await GetOrThrowAsync(id, companyId, ct);

            productPlatform.Activate();

            _productPlatformRepository.Update(productPlatform);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<ProductPlatform> GetOrThrowAsync(long id, long companyId, CancellationToken ct) =>
            await _productPlatformRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La relación producto-plataforma con ID {id} no fue encontrada.");

        internal static ProductPlatformResponse MapToResponse(ProductPlatform productPlatform)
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
                productPlatform.LastUpdatedAt);
        }
    }
}