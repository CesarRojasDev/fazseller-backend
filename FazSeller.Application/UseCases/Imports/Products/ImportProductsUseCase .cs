
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Application.UseCases.Skus;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Imports.Products
{
    public class ImportProductsUseCase : IImportProductsUseCase
    {
        private readonly IProductRepository _productRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IListingPricingService _listingPricing;
        private readonly IExcelProductImportReader _reader;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly ISkuGenerator _skuGenerator;

        public ImportProductsUseCase(
            IProductRepository productRepository,
            ISubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork,
            IExcelProductImportReader reader,
            ICategoryRepository categoryRepository,
            IBrandRepository brandRepository,
            ISkuGenerator skuGenerator,
            IListingPricingService listingPricing)
        {
            _productRepository = productRepository;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
            _reader = reader;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _skuGenerator = skuGenerator;
            _listingPricing = listingPricing;
        }

        public async Task<ImportProductsResponse> ExecuteAsync(ImportProductsRequest request, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(request.CompanyId, ct)
                ?? throw new ConflictException($"La empresa con ID {request.CompanyId} no tiene una suscripción activa.");

            var rows = _reader.Read(request.File).ToList();

            if (rows.Count == 0)
                throw new ValidationException("El archivo no contiene filas válidas para importar.");

            var errors = new List<ProductImportErrorDto>();
            var created = 0;
            var updated = 0;
            var skipped = 0;

            var seenSkus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var skusInFile = rows.Select(r => r.Sku).OfType<string>().ToList();
            var existingProducts = await _productRepository.GetByCompanyIdAndSkusAsync(request.CompanyId, skusInFile, ct);
            var existingBySku = existingProducts.ToDictionary(p => p.Sku, StringComparer.OrdinalIgnoreCase);

            var currentCount = await _productRepository.CountByCompanyIdAsync(request.CompanyId, ct);
            var newProductsCount = 0;

            var categories = await _categoryRepository.GetAllAsync(request.CompanyId, includeInactive: false, ct);
            var categoriesByName = categories.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
            var defaultCategory = categories.First(c => c.IsDefault);

            var brandsByName = (await _brandRepository.GetAllAsync(request.CompanyId, includeInactive: false, ct))
                .ToDictionary(b => b.Name, StringComparer.OrdinalIgnoreCase);

            // Filas sin SKU: se generan al final, cuando ya se conocen todos los SKU del archivo
            var movedProductIds = new List<long>();   // cambiaron de categoría
            var rowsWithoutSku = new List<(ProductImportRowDto Row, Category Category, Brand? Brand)>();

            foreach (var row in rows)
            {
                try
                {
                    Category? category = null;
                    if (row.Category is not null && !categoriesByName.TryGetValue(row.Category, out category))
                    {
                        errors.Add(new ProductImportErrorDto(
                            row.RowNumber, $"No existe una categoría activa con el nombre '{row.Category}'."));
                        skipped++;
                        continue;
                    }

                    Brand? brand = null;
                    if (row.Brand is not null && !brandsByName.TryGetValue(row.Brand, out brand))
                    {
                        errors.Add(new ProductImportErrorDto(
                            row.RowNumber, $"No existe una marca activa con el nombre '{row.Brand}'."));
                        skipped++;
                        continue;
                    }

                    if (row.Sku is not null && !seenSkus.Add(row.Sku))
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, $"SKU duplicado en el archivo: '{row.Sku}'."));
                        skipped++;
                        continue;
                    }

                    if (row.Sku is not null && existingBySku.TryGetValue(row.Sku, out var existing))
                    {
                        existing.Rename(row.Name);
                        if (row.IsActive) existing.Activate();
                        else existing.Deactivate();

                        // Sin categoría en el archivo, conserva la que ya tiene
                        if (category is not null && category.Id != existing.CategoryId)
                        {
                            existing.ChangeCategory(category.Id);
                            movedProductIds.Add(existing.Id);
                        }

                        if (brand is not null)
                            existing.ChangeBrand(brand.Id);

                        _productRepository.Update(existing);
                        updated++;
                    }
                    else
                    {
                        if (currentCount + newProductsCount + 1 > subscription.Plan.MaxProducts)
                        {
                            errors.Add(new ProductImportErrorDto(
                                row.RowNumber,
                                $"No se creó: alcanzaste el límite de {subscription.Plan.MaxProducts} producto(s) de tu plan '{subscription.Plan.Name}'."));
                            skipped++;
                            continue;
                        }

                        newProductsCount++;

                        if (row.Sku is null)
                        {
                            rowsWithoutSku.Add((row, category ?? defaultCategory, brand));
                            continue;
                        }

                        AddProduct(request.CompanyId, category ?? defaultCategory, brand, row.Sku, row);
                        created++;
                    }
                }
                catch (ArgumentException ex)
                {
                    errors.Add(new ProductImportErrorDto(row.RowNumber, ex.Message));
                    skipped++;
                }
            }

            // Los SKU generados y los productos se guardan juntos: si algo falla, se revierte todo
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                created += await AddWithGeneratedSkuAsync(request.CompanyId, rowsWithoutSku, seenSkus, ct);
                if (movedProductIds.Count > 0)
                    await _listingPricing.RefreshByProductsAsync(
                        request.CompanyId, movedProductIds, "Cambió la categoría del producto", ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }, ct);

            return new ImportProductsResponse(
                TotalRows: rows.Count,
                Created: created,
                Updated: updated,
                Skipped: skipped,
                Errors: errors
            );
        }

        private async Task<int> AddWithGeneratedSkuAsync(
            long companyId, List<(ProductImportRowDto Row, Category Category, Brand? Brand)> rows,
            HashSet<string> skusInFile, CancellationToken ct)
        {
            var pending = new List<(SkuRule Rule, ProductImportRowDto Row, Category Category, Brand? Brand)>();

            foreach (var group in rows.GroupBy(r => r.Category.Id))
            {
                var rule = await _skuGenerator.GetRuleAsync(companyId, group.Key, ct);
                pending.AddRange(group.Select(r => (rule, r.Row, r.Category, r.Brand)));
            }

            // Siempre en el mismo orden, para que dos importaciones simultáneas no se bloqueen entre sí
            foreach (var group in pending.GroupBy(p => p.Rule.Id).OrderBy(g => g.Key))
            {
                var items = group.OrderBy(p => p.Row.RowNumber).ToList();
                var skus = await _skuGenerator.TakeAsync(
                    items[0].Rule, items.Select(p => p.Brand?.Code).ToList(), skusInFile, ct);

                for (var i = 0; i < items.Count; i++)
                {
                    AddProduct(companyId, items[i].Category, items[i].Brand, skus[i], items[i].Row);
                    skusInFile.Add(skus[i]);
                }
            }

            return pending.Count;
        }

        private void AddProduct(long companyId, Category category, Brand? brand, string sku, ProductImportRowDto row)
        {
            var product = Product.Create(companyId, category.Id, sku, row.Name);
            product.ChangeBrand(brand?.Id);
            if (!row.IsActive) product.Deactivate();

            _productRepository.Add(product);
        }
    }
}