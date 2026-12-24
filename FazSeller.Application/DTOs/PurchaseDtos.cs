using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreatePurchaseRequest(
        long SupplierId,
        long WarehouseId,
        PurchaseDocumentType DocumentType,
        string? DocumentNumber,
        DateOnly PurchaseDate,
        IgvMode IgvMode,
        decimal Discount,
        string? Notes,
        List<CreatePurchaseItemRequest> Items,
        List<PurchasePaymentRequest>? Payments = null,
        DateOnly? ExpectedDeliveryDate = null,
        decimal DeliveryCost = 0,
        string? Carrier = null,
        string? TrackingCode = null);

    public record UpdateShippingRequest(
        DateOnly? ExpectedDeliveryDate, string? Carrier, string? TrackingCode);

    public record ReceivePurchaseRequest(string? DocumentNumber);

    public record CreatePurchaseItemRequest(long ProductId, int Quantity, decimal UnitCost);

    public record PurchasePaymentRequest(
        PaymentMethod Method, decimal Amount, DateOnly PaymentDate, string? OperationNumber);

    public record PurchaseFilterRequest(
        long? SupplierId, PurchaseStatus? Status, int Page = 1, int PageSize = 50);

    public record PurchaseItemResponse(
        long ProductId, string Sku, string? ProductName, int Quantity, decimal UnitCost);

    public record PurchasePaymentResponse(
        string Method, decimal Amount, DateOnly PaymentDate, string? OperationNumber,
        string? RegisteredByName);

    public record PurchaseResponse(
        long Id,
        string Code,
        long WarehouseId,
        long SupplierId,
        string SupplierName,
        string? SupplierDocumentNumber,
        string DocumentType,
        string? DocumentNumber,
        DateOnly PurchaseDate,
        DateOnly? ExpectedDeliveryDate,
        string? Carrier,
        string? TrackingCode,
        string IgvMode,
        decimal Subtotal,
        decimal Discount,
        decimal DeliveryCost,
        decimal TaxableBase,
        decimal Igv,
        decimal Total,
        string? Notes,
        string Status,
        DateTime CreatedAt,
        List<PurchaseItemResponse> Items,
        decimal PaidAmount,
        decimal Balance,
        List<PurchasePaymentResponse> Payments,
        string? CreatedByName,
        string? ReceivedByName,
        DateTime? ReceivedAt,
        string? CancelledByName,
        DateTime? CancelledAt);
}