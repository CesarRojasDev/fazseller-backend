
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Imports.Products
{
    public class ImportProductsUseCase : IImportProductsUseCase
    {
        private readonly IProductRepository _productRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExcelProductImportReader _reader;

        public ImportProductsUseCase(
            IProductRepository productRepository,
            ISubscriptionRepository subscriptionRepository,
            IUnitOfWork unitOfWork,
            IExcelProductImportReader reader)
        {
            _productRepository = productRepository;
            _subscriptionRepository = subscriptionRepository;
            _unitOfWork = unitOfWork;
            _reader = reader;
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

            var skusInFile = rows.Select(r => r.Sku).ToList();
            var existingProducts = await _productRepository.GetByCompanyIdAndSkusAsync(request.CompanyId, skusInFile, ct);
            var existingBySku = existingProducts.ToDictionary(p => p.Sku, StringComparer.OrdinalIgnoreCase);

            var currentCount = await _productRepository.CountByCompanyIdAsync(request.CompanyId, ct);
            var newProductsCount = 0;

            foreach (var row in rows)
            {
                try
                {
                    if (!seenSkus.Add(row.Sku))
                    {
                        errors.Add(new ProductImportErrorDto(row.RowNumber, $"SKU duplicado en el archivo: '{row.Sku}'."));
                        skipped++;
                        continue;
                    }

                    if (existingBySku.TryGetValue(row.Sku, out var existing))
                    {
                        existing.Rename(row.Name);
                        if (row.IsActive) existing.Activate();
                        else existing.Deactivate();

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

                        var product = Product.Create(request.CompanyId, row.Sku, row.Name);
                        if (!row.IsActive) product.Deactivate();

                        _productRepository.Add(product);
                        newProductsCount++;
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

            return new ImportProductsResponse(
                TotalRows: rows.Count,
                Created: created,
                Updated: updated,
                Skipped: skipped,
                Errors: errors
            );
        }
    }
}