using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Products
{
    public class ProductUseCases : IProductUseCases
    {
        private readonly IProductRepository _productRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductUseCases(
            IProductRepository productRepository,
            ISubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<ProductResponse>> GetAllAsync(long companyId, ProductFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _productRepository.GetAllAsync(companyId, filter, ct);

            var items = paged.Items.Select(MapToResponse).ToList();

            return new PagedResponse<ProductResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<IReadOnlyList<ProductResponse>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default)
        {
            var products = await _productRepository.GetByCompanyIdAsync(companyId, ct);
            return products.Select(MapToResponse).ToList();
        }

        public async Task<ProductResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            return MapToResponse(product);
        }

        public async Task<ProductResponse> CreateAsync(long companyId, CreateProductRequest request, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct)
                ?? throw new ConflictException($"La empresa con ID {companyId} no tiene una suscripción activa.");

            var currentCount = await _productRepository.CountByCompanyIdAsync(companyId, ct);

            if (currentCount >= subscription.Plan.MaxProducts)
                throw new ConflictException(
                    $"Alcanzaste el límite de {subscription.Plan.MaxProducts} producto(s) permitidos por tu plan '{subscription.Plan.Name}'. " +
                    "Actualiza tu plan para agregar más.");

            var sku = request.Sku?.Trim();
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("El SKU es obligatorio.");

            var skuExists = await _productRepository.ExistsBySkuAsync(companyId, sku, ct);
            if (skuExists)
                throw new ConflictException($"Ya existe un producto con el SKU '{sku}' en esta empresa.");

            if (request.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");

            var product = Product.Create(
                companyId,
                sku,
                request.Name,
                request.Description,
                request.Price,
                request.Cost,
                request.ImageUrl);

            if (!request.IsActive)
                product.Deactivate();

            _productRepository.Add(product);
            await _unitOfWork.SaveChangesAsync(ct);   // aquí se asigna product.Id

            if (request.Stock > 0)
            {
                var movement = product.AddStock(request.Stock, StockMovementType.InitialStock, product.Id);
                _productRepository.AddStockMovement(movement);
                await _unitOfWork.SaveChangesAsync(ct);
            }

            return MapToResponse(product);
        }

        public async Task<ProductResponse> RenameAsync(long id, long companyId, RenameProductRequest request, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            product.Rename(request.Name);

            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(product);
        }

        public async Task DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            product.Deactivate();

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            product.Activate();

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<ProductResponse> ChangeSkuAsync(long id, long companyId, ChangeSkuRequest request, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            var sku = request.Sku?.Trim();
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("El SKU es obligatorio.");

            if (!string.Equals(sku, product.Sku, StringComparison.OrdinalIgnoreCase)
                && await _productRepository.ExistsBySkuAsync(companyId, sku, ct))
                throw new ConflictException($"Ya existe un producto con el SKU '{sku}' en esta empresa.");

            product.ChangeSku(sku);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(product);
        }

        internal static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse(
                product.Id,
                product.Sku,
                product.Name,
                product.Description,
                product.Price,
                product.Cost,
                product.Stock,
                product.ImageUrl,
                product.IsActive);
        }
    }
}