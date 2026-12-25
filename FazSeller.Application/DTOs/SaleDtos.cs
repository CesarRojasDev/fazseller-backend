using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CancelSaleRequest(string Reason);
    public record IssueNoteRequest(
    long DocumentId, SaleDocumentType Type, decimal Total, string Reason);
    // El precio NO viaja en el request: el backend lo toma del producto.
    public record CreateSaleRequest(
        long? CustomerId,
        SaleDocumentType DocumentType,
        string? CustomerDocumentNumber,
        decimal Discount,
        string? Notes,
        List<CreateSaleItemRequest> Items,
        List<CreateSalePaymentRequest> Payments,
        long? WarehouseId = null);

    public record CreateSaleItemRequest(long ProductId, int Quantity);

    public record CreateSalePaymentRequest(PaymentMethod Method, decimal Amount, string? Reference);

    public record SaleFilterRequest(
        long? CustomerId, SaleStatus? Status, SaleDocumentType? DocumentType,
        DateOnly? From, DateOnly? To, string? Search, int Page = 1, int PageSize = 50);

    public record SaleItemResponse(
        long ProductId, string Sku, string? ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

    public record SalePaymentResponse(string Method, decimal Amount, string? Reference);

    public record SaleDocumentResponse(
        long Id, string Type, string DocumentNumber, string? CustomerDocumentNumber,
        DateTime IssuedAt, decimal TaxableBase, decimal Igv, decimal Total,
        string Status, long? ReferenceDocumentId, string? Reason);

    public record SaleResponse(
        long Id, string Code, long? CustomerId, long? ParentSaleId, DateTime SoldAt,
        decimal Subtotal, decimal Discount, decimal Total, decimal AmountPaid, decimal ChangeGiven,
        string? Notes, string Status, DateTime CreatedAt,
        List<SaleItemResponse> Items,
        List<SalePaymentResponse> Payments,
        List<SaleDocumentResponse> Documents,
        long CreatedByUserId,
        long? UpdatedByUserId,
        long? CancelledByUserId,
        DateTime? CancelledAt,
        string? CancelReason,
        string? CreatedByName = null,
        string? CancelledByName = null);
}