using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Imports.ProductPlatforms
{
    public class ImportProductPlatformsUseCase : IImportProductPlatformsUseCase
    {
        private readonly IProductRepository _productRepository;
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly IProductPlatformRepository _productPlatformRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExcelProductPlatformImportReader _reader;

        public ImportProductPlatformsUseCase(
            IProductRepository productRepository,
            IPlatformAccountRepository platformAccountRepository,
            IProductPlatformRepository productPlatformRepository,
            IUnitOfWork unitOfWork,
            IExcelProductPlatformImportReader reader)
        {
            _productRepository = productRepository;
            _platformAccountRepository = platformAccountRepository;
            _productPlatformRepository = productPlatformRepository;
            _unitOfWork = unitOfWork;
            _reader = reader;
        }

        public async Task<ImportProductPlatformsResponse> ExecuteAsync(ImportProductPlatformsRequest request, CancellationToken ct = default)
        {
            // La cuenta debe pertenecer a la empresa del usuario (multi-tenant).
            var account = await _platformAccountRepository.GetByIdAsync(request.PlatformAccountId, request.CompanyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {request.PlatformAccountId} no fue encontrada.");

            if (!account.IsActive)
                throw new ConflictException($"La cuenta de plataforma '{account.Name}' está inactiva.");

            var rows = _reader.Read(request.File).ToList();

            if (rows.Count == 0)
                throw new ValidationException("El archivo no contiene filas válidas para importar.");

            var errors = new List<ProductImportErrorDto>();
            var created = 0;
            var updated = 0;
            var skipped = 0;

            var seenSkus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Productos de la empresa que aparecen en el archivo
            var skusInFile = rows.Select(r => r.Sku).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var products = await _productRepository.GetByCompanyIdAndSkusAsync(request.CompanyId, skusInFile, ct);

            var productsBySku = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
            foreach (var product in products)
                productsBySku.TryAdd(product.Sku, product);

            // Relaciones ya existentes en esta cuenta para esos productos
            var existing = await _productPlatformRepository.GetByAccountAndProductIdsAsync(
                account.Id, request.CompanyId, products.Select(p => p.Id), ct);

            var existingByProductId = existing
                .GroupBy(pp => pp.ProductId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var row in rows)
            {
                try
                {
                    if (row.ParseError is not null)
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, row.ParseError));
                        skipped++;
                        continue;
                    }

                    if (!seenSkus.Add(row.Sku))
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, $"SKU duplicado en el archivo: '{row.Sku}'."));
                        skipped++;
                        continue;
                    }

                    // Se valida antes de tocar la entidad para no dejarla a medio modificar.
                    if (row.Price < 0)
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, "El precio no puede ser negativo."));
                        skipped++;
                        continue;
                    }

                    if (row.Stock < 0)
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, "El stock no puede ser negativo."));
                        skipped++;
                        continue;
                    }

                    if (!productsBySku.TryGetValue(row.Sku, out var productFound))
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, $"No existe un producto con el SKU '{row.Sku}'. Impórtalo primero en Productos."));
                        skipped++;
                        continue;
                    }

                    if (!productFound.IsActive)
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, $"El producto '{row.Sku}' está inactivo."));
                        skipped++;
                        continue;
                    }

                    if (existingByProductId.TryGetValue(productFound.Id, out var productPlatform))
                    {
                        // Celda vacía = no cambiar
                        if (row.PlatformSku is not null)
                            productPlatform.ChangePlatformSku(row.PlatformSku);

                        if (row.Price.HasValue)
                            productPlatform.UpdatePrice(row.Price);

                        if (row.Stock.HasValue)
                            productPlatform.UpdateStock(row.Stock);

                        if (row.IsActive is true && !productPlatform.IsActive)
                            productPlatform.Activate();
                        else if (row.IsActive is false && productPlatform.IsActive)
                            productPlatform.Deactivate();

                        _productPlatformRepository.Update(productPlatform);
                        updated++;
                    }
                    else
                    {
                        var newProductPlatform = ProductPlatform.Create(
                            productFound.Id,
                            account.Id,
                            row.PlatformSku,
                            row.Price,
                            row.Stock);

                        if (row.IsActive is false)
                            newProductPlatform.Deactivate();

                        _productPlatformRepository.Add(newProductPlatform);
                        created++;
                    }
                }
                catch (ArgumentException ex)
                {
                    errors.Add(new ProductImportErrorDto(row.RowNumber, ex.Message));
                    skipped++;
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);

            return new ImportProductPlatformsResponse(
                TotalRows: rows.Count,
                Created: created,
                Updated: updated,
                Skipped: skipped,
                Errors: errors
            );
        }
    }
}