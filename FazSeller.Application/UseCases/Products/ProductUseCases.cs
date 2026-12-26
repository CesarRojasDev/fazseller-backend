using System.Text.Json;
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Application.UseCases.Skus;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Products
{
    public class ProductUseCases : IProductUseCases
    {
        private readonly IProductRepository _productRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IListingPricingService _listingPricing;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly ISkuGenerator _skuGenerator;

        public ProductUseCases(
            IProductRepository productRepository,
            ISubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork,
            IWarehouseRepository warehouseRepository,
            ICategoryRepository categoryRepository,
            IBrandRepository brandRepository,
            ISkuGenerator skuGenerator,
            IListingPricingService listingPricing)
        {
            _productRepository = productRepository;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
            _warehouseRepository = warehouseRepository;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _skuGenerator = skuGenerator;
            _listingPricing = listingPricing;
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

            if (request.CategoryId is not { } categoryId)
                throw new ValidationException("La categoría es obligatoria.");

            var category = await FindActiveCategoryAsync(categoryId, companyId, ct);
            var brand = request.BrandId is { } brandId
                ? await FindActiveBrandAsync(brandId, companyId, ct)
                : null;

            // Si el usuario escribe un SKU se respeta; si va vacío se genera al guardar
            var sku = request.Sku?.Trim();
            if (!string.IsNullOrEmpty(sku) && await _productRepository.ExistsBySkuAsync(companyId, sku, ct))
                throw new ConflictException($"Ya existe un producto con el SKU '{sku}' en esta empresa.");

            if (request.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");

            // Se valida antes de guardar el producto
            Warehouse? warehouse = null;
            if (request.Stock > 0)
            {
                warehouse = request.WarehouseId is { } warehouseId
                    ? await _warehouseRepository.GetByIdAsync(warehouseId, companyId, ct)
                    : await _warehouseRepository.GetDefaultAsync(companyId, ct);

                if (warehouse is null || !warehouse.IsActive)
                    throw new NotFoundException("No se encontró un almacén activo para el stock inicial.");
            }

            Product product = null!;

            // SKU, producto y stock inicial se guardan juntos: si algo falla, se revierte todo
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (string.IsNullOrEmpty(sku))
                {
                    var rule = await _skuGenerator.GetRuleAsync(companyId, category.Id, ct);
                    sku = (await _skuGenerator.TakeAsync(rule, [brand?.Code], ct: ct))[0];
                }

                product = Product.Create(
                    companyId,
                    category.Id,
                    sku,
                    request.Name,
                    request.Description,
                    request.Price,
                    request.Cost,
                    request.ImageUrl);

                product.ChangeBrand(brand?.Id);
                product.SetAttributes(category, request.Attributes ?? []);

                if (!request.IsActive)
                    product.Deactivate();

                _productRepository.Add(product);
                await _unitOfWork.SaveChangesAsync(ct);   // aquí se asigna product.Id

                if (warehouse is not null)
                {
                    var movement = product.AddStock(
                        request.Stock, StockMovementType.InitialStock, product.Id, warehouse.Id);
                    _productRepository.AddStockMovement(movement);
                    await _unitOfWork.SaveChangesAsync(ct);
                }
            }, ct);

            return MapToResponse(product);
        }

        public async Task<ProductResponse> UpdateAsync(long id, long companyId, UpdateProductRequest request, CancellationToken ct = default)
        {
            var product = await _productRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

            var sku = request.Sku?.Trim();
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("El SKU es obligatorio.");

            if (!string.Equals(sku, product.Sku, StringComparison.OrdinalIgnoreCase)
                && await _productRepository.ExistsBySkuAsync(companyId, sku, ct))
                throw new ConflictException($"Ya existe un producto con el SKU '{sku}' en esta empresa.");

            var (previousCost, previousCategoryId) = (product.Cost, product.CategoryId);

            var category = product.Category;
            if (request.CategoryId is { } categoryId && categoryId != product.CategoryId)
            {
                category = await FindActiveCategoryAsync(categoryId, companyId, ct);
                product.ChangeCategory(category.Id);
            }

            if (request.BrandId != product.BrandId)
                product.ChangeBrand(request.BrandId is { } brandId
                    ? (await FindActiveBrandAsync(brandId, companyId, ct)).Id
                    : null);

            if (request.Attributes is not null)
                product.SetAttributes(category, request.Attributes);

            // aquí va
            product.Update(sku, request.Name, request.Description,
                request.Price, request.Cost, request.ImageUrl, request.IsActive);

            // El precio automático de sus publicaciones depende del costo y de la categoría
            if (product.Cost != previousCost || product.CategoryId != previousCategoryId)
                await _listingPricing.RefreshByProductsAsync(
                    companyId, [product.Id],
                    product.Cost != previousCost ? "Cambió el costo del producto" : "Cambió la categoría del producto", ct);

            await _unitOfWork.SaveChangesAsync(ct);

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

        private async Task<Category> FindActiveCategoryAsync(long id, long companyId, CancellationToken ct)
        {
            var category = await _categoryRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La categoría con ID {id} no fue encontrada.");

            return category.IsActive
                ? category
                : throw new ConflictException($"La categoría '{category.Name}' está inactiva.");
        }

        private async Task<Brand> FindActiveBrandAsync(long id, long companyId, CancellationToken ct)
        {
            var brand = await _brandRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La marca con ID {id} no fue encontrada.");

            return brand.IsActive
                ? brand
                : throw new ConflictException($"La marca '{brand.Name}' está inactiva.");
        }

        internal static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse(
                product.Id,
                product.CategoryId,
                product.Category.Name,
                product.BrandId,
                product.Brand?.Name,
                product.Sku,
                product.Name,
                product.Description,
                product.Price,
                product.Cost,
                product.Stock,
                product.ImageUrl,
                product.IsActive,
                VisibleAttributes(product),
                product.Stocks
                    .Where(s => s.Quantity > 0)
                    .Select(s => new ProductStockResponse(
                        s.WarehouseId, s.Warehouse?.Name ?? string.Empty, s.Quantity))
                    .ToList());
        }

        // Solo lo que la categoría define hoy; lo demás sigue guardado, pero no se muestra
        private static Dictionary<string, JsonElement> VisibleAttributes(Product product) =>
            product.Category.Attributes
                .Where(a => product.Attributes.TryGetValue(a.Key, out var value) && a.HasValidType(value))
                .ToDictionary(a => a.Key, a => product.Attributes[a.Key]);
    }
}