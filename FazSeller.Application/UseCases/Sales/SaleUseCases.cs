using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Sales
{
    public class SaleUseCases : ISaleUseCases
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IListingPricingService _listingPricing;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly IProductPlatformRepository _productPlatformRepository;
        private readonly ICurrentUserService _currentUser;

        public SaleUseCases(
            ISaleRepository saleRepository,
            IUnitOfWork unitOfWork,
            IWarehouseRepository warehouseRepository,
            ICompanyRepository companyRepository,
            ICurrentUserService currentUser,
            IPlatformAccountRepository platformAccountRepository,
            IProductPlatformRepository productPlatformRepository,
            IListingPricingService listingPricing)
        {
            _saleRepository = saleRepository;
            _unitOfWork = unitOfWork;
            _warehouseRepository = warehouseRepository;
            _companyRepository = companyRepository;
            _currentUser = currentUser;
            _platformAccountRepository = platformAccountRepository;
            _productPlatformRepository = productPlatformRepository;
            _listingPricing = listingPricing;
        }

        public async Task<PagedResponse<SaleResponse>> GetAllAsync(
            long companyId, SaleFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _saleRepository.GetAllAsync(companyId, filter, ct);
            var items = await ToResponsesAsync(paged.Items, ct);

            return new PagedResponse<SaleResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<SaleResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            await ToResponseAsync(await FindAsync(id, companyId, ct), ct);

        public async Task<SaleResponse> CreateAsync(long companyId, CreateSaleRequest request, CancellationToken ct = default)
        {
            if (request.Items is null || request.Items.Count == 0)
                throw new ArgumentException("La venta debe tener al menos un producto.");

            if (request.Payments is null || request.Payments.Count == 0)
                throw new ArgumentException("La venta debe tener al menos un pago.");

            if (request.Items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("Las cantidades deben ser mayores a cero.");

            // Boleta y factura requieren datos fiscales verificados
            if (request.DocumentType is SaleDocumentType.Boleta or SaleDocumentType.Factura)
            {
                var company = await _companyRepository.GetByIdAsync(companyId, ct)
                    ?? throw new NotFoundException("La empresa no fue encontrada.");

                if (!company.CanInvoice)
                    throw new ConflictException(
                        "Tu empresa no tiene la facturación habilitada. Solo puedes emitir notas de venta.");
            }

            // Si un producto viene en dos líneas, se suman antes de validar el stock
            var lines = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            PlatformAccount? account = null;
            if (request.PlatformAccountId is { } accountId)
            {
                account = await _platformAccountRepository.GetByIdAsync(accountId, companyId, ct)
                    ?? throw new NotFoundException($"La cuenta de plataforma con ID {accountId} no fue encontrada.");

                if (!account.IsActive)
                    throw new ConflictException($"La cuenta de plataforma '{account.Name}' está inactiva.");

                if (Sale.NormalizeOrderNumber(request.PlatformOrderNumber) is { } orderNumber
                    && await _saleRepository.PlatformOrderExistsAsync(companyId, account.Id, orderNumber, ct))
                    throw new ConflictException($"La orden '{orderNumber}' ya está registrada en '{account.Name}'.");
            }

            // Sale del almacén elegido; si no llega ninguno, del de la cuenta o del principal
            var warehouse = (request.WarehouseId ?? account?.WarehouseId) is { } warehouseId
                ? await _warehouseRepository.GetByIdAsync(warehouseId, companyId, ct)
                : await _warehouseRepository.GetDefaultAsync(companyId, ct);

            if (warehouse is null || !warehouse.IsActive)
                throw new NotFoundException("No se encontró un almacén activo para la venta.");

            var products = await _saleRepository.GetProductsForUpdateAsync(
                companyId, lines.Select(l => l.ProductId).ToList(), ct);

            if (products.Count != lines.Count)
                throw new NotFoundException("Uno o más productos no fueron encontrados.");

            var productsById = products.ToDictionary(p => p.Id);

            var prices = await GetPricesAsync(companyId, account, products, ct);

            foreach (var line in lines)
            {
                var product = productsById[line.ProductId];
                var name = product.Name ?? product.Sku;

                if (!product.IsActive)
                    throw new ConflictException($"El producto '{name}' está inactivo.");

                if (prices[product.Id] is null)
                    throw new ConflictException(account is null
                        ? $"El producto '{name}' no tiene precio de venta."
                        : $"El producto '{name}' no está publicado con precio en '{account.Name}'.");

                // Se valida el stock del almacén, no el total
                var available = product.Stocks
                    .FirstOrDefault(s => s.WarehouseId == warehouse.Id)?.Quantity ?? 0;

                if (available < line.Quantity)
                    throw new ConflictException(
                        $"Stock insuficiente para '{name}' en {warehouse.Name}. Disponible: {available}.");
            }

            // La venta se arma y valida completa antes de tocar la base de datos
            var sale = Sale.Create(companyId, warehouse.Id, request.CustomerId, notes: request.Notes,
                platformAccountId: account?.Id, platformOrderNumber: request.PlatformOrderNumber);

            // El costo y la comisión se copian a la venta: si cambian después, su ganancia no se altera
            var rules = account is null ? null : await _listingPricing.GetRulesAsync(companyId, [account.Id], ct);

            foreach (var line in lines)
            {
                var product = productsById[line.ProductId];
                sale.AddItem(line.ProductId, line.Quantity, prices[line.ProductId]!.Value, product.Cost,
                    rules?.Resolve(account!, product.CategoryId).CommissionPercent);
            }

            if (request.Discount > 0)
                sale.ApplyDiscount(request.Discount);

            if (account is not null)
                sale.CalculatePlatformFees(account.FixedCost);

            foreach (var payment in request.Payments)
                sale.AddPayment(payment.Method, payment.Amount, payment.Reference);

            sale.Complete();

            var series = SaleDocument.SeriesFor(request.DocumentType);
            var correlative = await _saleRepository.GetLastCorrelativeAsync(companyId, series, ct) + 1;

            sale.IssueDocument(request.DocumentType, correlative, request.CustomerDocumentNumber);

            // Venta y stock se guardan juntos: si algo falla, se revierte todo
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // Paso 1: guarda venta + comprobante y asigna el Id de la venta,
                // que necesita el movimiento de stock.
                _saleRepository.Add(sale);
                await _unitOfWork.SaveChangesAsync(ct);

                // Paso 2: descuenta stock y registra los movimientos.
                foreach (var line in lines)
                {
                    var movement = productsById[line.ProductId]
                        .RemoveStock(line.Quantity, StockMovementType.Sale, sale.Id, sale.WarehouseId);

                    _saleRepository.AddStockMovement(movement);
                }

                // Paso 3: actualiza el stock a publicar en las plataformas.
                await _listingPricing.RefreshByProductsAsync(
                    companyId, productsById.Keys, $"Venta {sale.Code}", ct);

                await _unitOfWork.SaveChangesAsync(ct);
            }, ct);

            return await ToResponseAsync(await FindAsync(sale.Id, companyId, ct), ct);
        }

        public async Task<SaleResponse> AdjustPlatformFeesAsync(
            long id, long companyId, AdjustPlatformFeesRequest request, CancellationToken ct = default)
        {
            if (request.Commission is not { } commission || request.FixedCost is not { } fixedCost)
                throw new ArgumentException("Indica la comisión y el costo fijo; usa 0 si no hubo cobro.");

            var sale = await FindAsync(id, companyId, ct);

            if (sale.Status != SaleStatus.Completed)
                throw new ConflictException("Solo se puede corregir una venta completada.");

            sale.AdjustPlatformFees(commission, fixedCost);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(sale, ct);
        }

        public async Task<SaleResponse> CancelAsync(long id, long companyId, CancelSaleRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("El motivo de la anulación es obligatorio.");

            var sale = await FindAsync(id, companyId, ct);

            if (sale.Status == SaleStatus.Cancelled)
                throw new ConflictException("La venta ya se encuentra anulada.");

            if (sale.Status != SaleStatus.Completed)
                throw new ConflictException("Solo se pueden anular ventas completadas.");

            // Productos con tracking para devolver el stock
            var products = await _saleRepository.GetProductsForUpdateAsync(
                companyId, sale.Items.Select(i => i.ProductId).Distinct().ToList(), ct);
            var productsById = products.ToDictionary(p => p.Id);

            // 1. Boleta/factura vigente: se anula con una nota de crédito por el saldo pendiente
            var document = sale.Documents.FirstOrDefault(d =>
                !d.IsNote && d.Status == SaleDocumentStatus.Issued &&
                d.Type is SaleDocumentType.Boleta or SaleDocumentType.Factura);

            if (document is not null)
            {
                var credited = sale.Documents
                    .Where(d => d.Type == SaleDocumentType.NotaCredito
                             && d.ReferenceDocumentId == document.Id
                             && d.Status == SaleDocumentStatus.Issued)
                    .Sum(d => d.Total);

                var remaining = document.Total - credited;

                if (remaining > 0)
                {
                    var series = SaleDocument.SeriesFor(SaleDocumentType.NotaCredito, document.Type);
                    var correlative = await _saleRepository.GetLastCorrelativeAsync(companyId, series, ct) + 1;

                    sale.IssueNote(SaleDocumentType.NotaCredito, document, correlative, remaining, request.Reason);
                }
            }

            // 2. Anula la venta (el dominio verifica que no quede boleta/factura vigente)
            sale.Cancel(_currentUser.UserId, request.Reason);

            // 3. Devuelve el stock de cada línea
            foreach (var item in sale.Items)
            {
                var movement = productsById[item.ProductId]
                    .AddStock(item.Quantity, StockMovementType.SaleCancellation, sale.Id, sale.WarehouseId);

                _saleRepository.AddStockMovement(movement);
            }

            await _listingPricing.RefreshByProductsAsync(
                companyId, productsById.Keys, $"Venta anulada {sale.Code}", ct);

            // Un solo SaveChanges: nota de crédito, estado de la venta y stock en una operación atómica
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(await FindAsync(sale.Id, companyId, ct), ct);
        }

        // Venta directa: precio del producto. Venta en plataforma: el último precio publicado,
        // que es el que vio el comprador, aunque ya haya otro pendiente de publicar.
        private async Task<Dictionary<long, decimal?>> GetPricesAsync(
            long companyId, PlatformAccount? account, List<Product> products, CancellationToken ct)
        {
            if (account is null) return products.ToDictionary(p => p.Id, p => p.Price);

            var listings = (await _productPlatformRepository.GetByAccountAndProductIdsAsync(
                    account.Id, companyId, products.Select(p => p.Id), ct))
                .Where(l => l.IsActive)
                .ToDictionary(l => l.ProductId, l => l.SentPrice ?? l.CurrentPrice);

            return products.ToDictionary(p => p.Id, p => listings.GetValueOrDefault(p.Id));
        }

        private async Task<Sale> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _saleRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La venta con ID {id} no fue encontrada.");
        private async Task<SaleResponse> ToResponseAsync(Sale s, CancellationToken ct) =>
    (await ToResponsesAsync([s], ct))[0];

        private async Task<List<SaleResponse>> ToResponsesAsync(
            IEnumerable<Sale> sales, CancellationToken ct)
        {
            var list = sales.ToList();
            var ids = list
                .SelectMany(s => new long?[] { s.CreatedByUserId, s.CancelledByUserId })
                .OfType<long>()
                .Distinct()
                .ToList();

            var users = await _saleRepository.GetUserNamesAsync(ids, ct);

            return list.Select(s => MapToResponse(s) with
            {
                CreatedByName = users.GetValueOrDefault(s.CreatedByUserId),
                CancelledByName = s.CancelledByUserId is { } id ? users.GetValueOrDefault(id) : null
            }).ToList();
        }

        private static SaleResponse MapToResponse(Sale s) =>
            new(s.Id, s.Code, s.CustomerId, s.ParentSaleId, s.SoldAt,
                s.Subtotal, s.Discount, s.Total, s.AmountPaid, s.ChangeGiven,
                s.Notes, s.Status.ToString(), s.CreatedAt,
                s.Items.Select(i => new SaleItemResponse(
                    i.ProductId, i.Product.Sku, i.Product.Name, i.Quantity, i.UnitPrice, i.LineTotal,
                    i.UnitCost, i.CommissionPercent)).ToList(),
                s.Payments.Select(p => new SalePaymentResponse(
                    p.Method.ToString(), p.Amount, p.Reference)).ToList(),
                s.Documents.Select(d => new SaleDocumentResponse(
                    d.Id, d.Type.ToString(), d.DocumentNumber, d.CustomerDocumentNumber,
                    d.IssuedAt, d.TaxableBase, d.Igv, d.Total,
                    d.Status.ToString(), d.ReferenceDocumentId, d.Reason)).ToList(), s.CreatedByUserId, s.UpdatedByUserId,
                s.CancelledByUserId, s.CancelledAt, s.CancelReason,
                PlatformAccountId: s.PlatformAccountId, PlatformAccountName: s.PlatformAccount?.Name,
                PlatformOrderNumber: s.PlatformOrderNumber,
                Profit: MapProfit(s));

        private static SaleProfitResponse MapProfit(Sale s)
        {
            var issue = s.Status == SaleStatus.Cancelled ? "La venta fue anulada."
                : s.ItemsCost is null ? "Sin costo: falta el costo de algún producto al momento de vender."
                : s.PlatformAccountId is not null && s.PlatformCommission is null
                    ? "Falta la comisión: la cuenta no tenía una regla al vender."
                : null;

            return new SaleProfitResponse(
                s.ItemsCost, s.PlatformCommission, s.PlatformFixedCost, s.Profit,
                s.Profit is { } profit && s.Total > 0
                    ? Math.Round(profit * 100 / s.Total, 2, MidpointRounding.AwayFromZero)
                    : null,
                issue);
        }
    }
}