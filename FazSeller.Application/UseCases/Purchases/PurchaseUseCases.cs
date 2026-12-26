using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Purchases
{
    public class PurchaseUseCases : IPurchaseUseCases
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IListingPricingService _listingPricing;

        public PurchaseUseCases(IPurchaseRepository purchaseRepository, ICurrentUserService currentUser, IUnitOfWork unitOfWork,
            IListingPricingService listingPricing)
        {
            _purchaseRepository = purchaseRepository;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _listingPricing = listingPricing;
        }

        public async Task<PagedResponse<PurchaseResponse>> GetAllAsync(
            long companyId, PurchaseFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _purchaseRepository.GetAllAsync(companyId, filter, ct);
            var items = await ToResponsesAsync(paged.Items, ct);

            return new PagedResponse<PurchaseResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<PurchaseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            await ToResponseAsync(await FindAsync(id, companyId, ct), ct);

        public async Task<PurchaseResponse> CreateAsDraftAsync(
            long companyId, CreatePurchaseRequest request, CancellationToken ct = default)
        {
            var purchase = await BuildPurchaseAsync(companyId, request, ct);

            _purchaseRepository.Add(purchase);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(await FindAsync(purchase.Id, companyId, ct), ct);
        }

        public async Task<PurchaseResponse> CreateAsOrderedAsync(
            long companyId, CreatePurchaseRequest request, CancellationToken ct = default)
        {
            var purchase = await BuildPurchaseAsync(companyId, request, ct);
            purchase.MarkAsOrdered();

            _purchaseRepository.Add(purchase);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(await FindAsync(purchase.Id, companyId, ct), ct);
        }

        public async Task<PurchaseResponse> CreateAndReceiveAsync(
            long companyId, CreatePurchaseRequest request, CancellationToken ct = default)
        {
            var purchase = await BuildPurchaseAsync(companyId, request, ct);

            // Se valida antes de guardar, para no dejar un borrador suelto
            if (request.DocumentType is PurchaseDocumentType.Factura or PurchaseDocumentType.Boleta
                && purchase.DocumentNumber is null)
                throw new ArgumentException("El número de documento es obligatorio para recibir.");

            if (purchase.Payments.Count == 0)
                throw new ArgumentException("Registra al menos un pago para recibir la compra.");

            // Compra y stock se guardan juntos: si algo falla, se revierte todo
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // 1er guardado: genera el Id que usan los movimientos de stock
                _purchaseRepository.Add(purchase);
                await _unitOfWork.SaveChangesAsync(ct);

                await ApplyReceiveAsync(await FindAsync(purchase.Id, companyId, ct), ct);

                // 2do guardado: estado, stock, costo y movimientos
                await _unitOfWork.SaveChangesAsync(ct);
            }, ct);

            return await ToResponseAsync(await FindAsync(purchase.Id, companyId, ct), ct);
        }

        public async Task<PurchaseResponse> OrderAsync(long id, long companyId, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status != PurchaseStatus.Draft)
                throw new ConflictException("Solo se puede pedir una compra en borrador.");

            purchase.MarkAsOrdered();
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(purchase, ct);
        }

        public async Task<PurchaseResponse> ReceiveAsync(
            long id, long companyId, ReceivePurchaseRequest? request = null, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status is not (PurchaseStatus.Draft or PurchaseStatus.Ordered))
                throw new ConflictException("La compra ya fue recibida o anulada.");

            if (purchase.Payments.Count == 0)
                throw new ConflictException("Registra al menos un pago antes de recibir la compra.");

            var number = request?.DocumentNumber?.Trim().ToUpperInvariant();

            if (!string.IsNullOrEmpty(number) && number != purchase.DocumentNumber)
            {
                await EnsureUniqueDocumentAsync(
                    companyId, purchase.SupplierId, purchase.DocumentType, number, ct);
                purchase.SetDocumentNumber(number);
            }

            await ApplyReceiveAsync(purchase, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(purchase, ct);
        }

        public async Task<PurchaseResponse> UpdateShippingAsync(
            long id, long companyId, UpdateShippingRequest request, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status is not (PurchaseStatus.Draft or PurchaseStatus.Ordered))
                throw new ConflictException("La compra ya fue recibida o anulada.");

            purchase.SetShippingInfo(request.ExpectedDeliveryDate, request.Carrier, request.TrackingCode);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(purchase, ct);
        }

        public async Task<PurchaseResponse> AddPaymentAsync(
            long id, long companyId, PurchasePaymentRequest request, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status == PurchaseStatus.Cancelled)
                throw new ConflictException("No se puede pagar una compra anulada.");

            purchase.AddPayment(request.Method, request.Amount, request.PaymentDate, request.OperationNumber);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(purchase, ct);
        }

        public async Task<PurchaseResponse> CancelAsync(long id, long companyId, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status is not (PurchaseStatus.Draft or PurchaseStatus.Ordered)
                || purchase.Payments.Count > 0)
                throw new ConflictException("Solo se puede anular una compra sin recibir y sin pagos.");

            purchase.Cancel(_currentUser.UserId);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(purchase, ct);
        }

        private async Task<Purchase> BuildPurchaseAsync(
            long companyId, CreatePurchaseRequest request, CancellationToken ct)
        {
            if (request.Items is null || request.Items.Count == 0)
                throw new ArgumentException("La compra debe tener al menos un producto.");

            if (!await _purchaseRepository.SupplierExistsAsync(companyId, request.SupplierId, ct))
                throw new NotFoundException($"El proveedor con ID {request.SupplierId} no fue encontrado.");

            if (!await _purchaseRepository.WarehouseExistsAsync(companyId, request.WarehouseId, ct))
                throw new NotFoundException($"El almacén con ID {request.WarehouseId} no fue encontrado.");

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();

            if (await _purchaseRepository.CountProductsAsync(companyId, productIds, ct) != productIds.Count)
                throw new NotFoundException("Uno o más productos no fueron encontrados.");

            if (!string.IsNullOrWhiteSpace(request.DocumentNumber))
                await EnsureUniqueDocumentAsync(
                    companyId, request.SupplierId, request.DocumentType,
                    request.DocumentNumber.Trim().ToUpperInvariant(), ct);

            var purchase = Purchase.Create(
                companyId, request.SupplierId, request.WarehouseId, request.DocumentType,
                request.DocumentNumber, request.PurchaseDate, request.IgvMode,
                request.ExpectedDeliveryDate, request.Notes,
                request.Carrier, request.TrackingCode);

            foreach (var item in request.Items)
                purchase.AddItem(item.ProductId, item.Quantity, item.UnitCost);

            if (request.DeliveryCost != 0)
                purchase.SetDeliveryCost(request.DeliveryCost);

            if (request.Discount != 0)
                purchase.ApplyDiscount(request.Discount);

            foreach (var p in request.Payments ?? [])
                purchase.AddPayment(p.Method, p.Amount, p.PaymentDate, p.OperationNumber);

            return purchase;
        }

        private async Task EnsureUniqueDocumentAsync(
            long companyId, long supplierId, PurchaseDocumentType type, string number, CancellationToken ct)
        {
            if (await _purchaseRepository.ExistsDocumentAsync(companyId, supplierId, type, number, ct))
                throw new ConflictException("Ya existe una compra con este documento para este proveedor.");
        }

        private async Task ApplyReceiveAsync(Purchase purchase, CancellationToken ct)
        {
            purchase.MarkAsReceived(_currentUser.UserId);

            foreach (var item in purchase.Items)
            {
                var movement = item.Product.ReceivePurchase(
                    item.Quantity, purchase.GetInventoryUnitCost(item, hasTaxCredit: false),
                    purchase.Id, purchase.WarehouseId);

                _purchaseRepository.AddStockMovement(movement);
            }

            // La recepción cambia el costo y el stock de lo que está publicado en plataformas
            await _listingPricing.RefreshByProductsAsync(
                purchase.CompanyId, purchase.Items.Select(i => i.ProductId),
                $"Compra recibida {purchase.Code}", ct);
        }

        private async Task<Purchase> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _purchaseRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La compra con ID {id} no fue encontrada.");

        private async Task<PurchaseResponse> ToResponseAsync(Purchase p, CancellationToken ct) =>
            (await ToResponsesAsync([p], ct))[0];

        private async Task<List<PurchaseResponse>> ToResponsesAsync(
            IEnumerable<Purchase> purchases, CancellationToken ct)
        {
            var list = purchases.ToList();

            var ids = list
                .SelectMany(p => p.Payments.Select(x => (long?)x.CreatedByUserId)
                    .Concat(new long?[] { p.CreatedByUserId, p.ReceivedByUserId, p.CancelledByUserId }))
                .OfType<long>()
                .Distinct()
                .ToList();

            var users = await _purchaseRepository.GetUserNamesAsync(ids, ct);

            return list.Select(p => MapToResponse(p, users)).ToList();
        }

        private static PurchaseResponse MapToResponse(Purchase p, Dictionary<long, string> users)
        {
            string? NameOf(long? id) => id is { } value ? users.GetValueOrDefault(value) : null;

            return new(
                p.Id, p.Code, p.WarehouseId, p.SupplierId, p.Supplier.Name, p.Supplier.DocumentNumber,
                p.DocumentType.ToString(), p.DocumentNumber, p.PurchaseDate,
                p.ExpectedDeliveryDate, p.Carrier, p.TrackingCode, p.IgvMode.ToString(),
                p.Subtotal, p.Discount, p.DeliveryCost, p.TaxableBase, p.Igv, p.Total,
                p.Notes, p.Status.ToString(), p.CreatedAt,
                p.Items.Select(i => new PurchaseItemResponse(
                    i.ProductId, i.Product.Sku, i.Product.Name, i.Quantity, i.UnitCost)).ToList(),
                p.PaidAmount, p.Balance,
                p.Payments.Select(x => new PurchasePaymentResponse(
                    x.Method.ToString(), x.Amount, x.PaymentDate, x.OperationNumber,
                    NameOf(x.CreatedByUserId))).ToList(),
                NameOf(p.CreatedByUserId),
                NameOf(p.ReceivedByUserId), p.ReceivedAt,
                NameOf(p.CancelledByUserId), p.CancelledAt);
        }
    }
}