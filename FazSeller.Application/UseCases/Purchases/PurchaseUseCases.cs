using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Purchases
{
    public class PurchaseUseCases : IPurchaseUseCases
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseUseCases(IPurchaseRepository purchaseRepository, IUnitOfWork unitOfWork)
        {
            _purchaseRepository = purchaseRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<PurchaseResponse>> GetAllAsync(long companyId, PurchaseFilterRequest filter, CancellationToken ct = default)
        {
            var paged = await _purchaseRepository.GetAllAsync(companyId, filter, ct);
            var items = paged.Items.Select(MapToResponse).ToList();

            return new PagedResponse<PurchaseResponse>(
                items, paged.Page, paged.PageSize, paged.TotalItems, paged.TotalPages);
        }

        public async Task<PurchaseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindAsync(id, companyId, ct));

        public async Task<PurchaseResponse> CreateAsDraftAsync(
          long companyId, CreatePurchaseRequest request, CancellationToken ct = default)
        {
            var purchase = await BuildPurchaseAsync(companyId, request, ct);

            _purchaseRepository.Add(purchase);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(await FindAsync(purchase.Id, companyId, ct));
        }

        public async Task<PurchaseResponse> CreateAndReceiveAsync(
           long companyId, CreatePurchaseRequest request, CancellationToken ct = default)
        {
            var purchase = await BuildPurchaseAsync(companyId, request, ct);

            _purchaseRepository.Add(purchase);
            await _unitOfWork.SaveChangesAsync(ct);

            var saved = await FindAsync(purchase.Id, companyId, ct);   // carga Items + Product
            ApplyReceive(saved);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(saved);
        }

        public async Task<PurchaseResponse> ReceiveAsync(long id, long companyId, CancellationToken ct = default)
        {
            var purchase = await FindAsync(id, companyId, ct);

            if (purchase.Status != PurchaseStatus.Draft)
                throw new ConflictException("Solo se puede recibir una compra en borrador.");

            ApplyReceive(purchase);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(purchase);
        }

        private async Task<Purchase> BuildPurchaseAsync(
    long companyId, CreatePurchaseRequest request, CancellationToken ct)
        {
            if (request.Items is null || request.Items.Count == 0)
                throw new ArgumentException("La compra debe tener al menos un producto.");

            if (!await _purchaseRepository.SupplierExistsAsync(companyId, request.SupplierId, ct))
                throw new NotFoundException($"El proveedor con ID {request.SupplierId} no fue encontrado.");

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();

            if (await _purchaseRepository.CountProductsAsync(companyId, productIds, ct) != productIds.Count)
                throw new NotFoundException("Uno o más productos no fueron encontrados.");

            if (!string.IsNullOrWhiteSpace(request.DocumentNumber) &&
                await _purchaseRepository.ExistsDocumentAsync(
                    companyId, request.SupplierId, request.DocumentType,
                    request.DocumentNumber.Trim().ToUpperInvariant(), ct))
                throw new ConflictException("Ya existe una compra con este documento para este proveedor.");

            var purchase = Purchase.Create(
                companyId, request.SupplierId, request.DocumentType,
                request.DocumentNumber, request.PurchaseDate, request.IgvMode, request.Notes);

            foreach (var item in request.Items)
                purchase.AddItem(item.ProductId, item.Quantity, item.UnitCost);

            if (request.Discount > 0)
                purchase.ApplyDiscount(request.Discount);

            return purchase;
        }

        private void ApplyReceive(Purchase purchase)
        {
            purchase.MarkAsReceived();

            foreach (var item in purchase.Items)
            {
                var movement = item.Product.ReceivePurchase(
                    item.Quantity, purchase.GetInventoryUnitCost(item), purchase.Id);

                _purchaseRepository.AddStockMovement(movement);
            }
        }
        private async Task<Purchase> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _purchaseRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La compra con ID {id} no fue encontrada.");

        private static PurchaseResponse MapToResponse(Purchase p) =>
            new(p.Id, p.SupplierId, p.DocumentType.ToString(), p.DocumentNumber, p.PurchaseDate,
                p.IgvMode.ToString(), p.Subtotal, p.Discount, p.TaxableBase, p.Igv, p.Total, p.Notes,
                p.Status.ToString(), p.CreatedAt,
                p.Items.Select(i => new PurchaseItemResponse(
                    i.ProductId, i.Product.Sku, i.Product.Name, i.Quantity, i.UnitCost)).ToList());
    }
}