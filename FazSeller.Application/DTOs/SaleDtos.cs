using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CancelSaleRequest(string Reason);

    // Montos que cobró la plataforma, si no coinciden con los calculados
    public record AdjustPlatformFeesRequest(decimal? Commission, decimal? FixedCost);
    public record IssueNoteRequest(
    long DocumentId, SaleDocumentType Type, decimal Total, string Reason);
    // El precio NO viaja en el request: el backend lo toma del producto o, si la venta
    // viene de una cuenta de plataforma, del precio publicado en esa cuenta.
    public record CreateSaleRequest(
        long? CustomerId,
        SaleDocumentType DocumentType,
        string? CustomerDocumentNumber,
        decimal Discount,
        string? Notes,
        List<CreateSaleItemRequest> Items,
        List<CreateSalePaymentRequest> Payments,
        long? WarehouseId = null,
        long? PlatformAccountId = null,
        string? PlatformOrderNumber = null);   // obligatorio si hay PlatformAccountId

    public record CreateSaleItemRequest(long ProductId, int Quantity);

    public record CreateSalePaymentRequest(PaymentMethod Method, decimal Amount, string? Reference);

    public record SaleFilterRequest(
        long? CustomerId, SaleStatus? Status, SaleDocumentType? DocumentType,
        DateOnly? From, DateOnly? To, string? Search, int Page = 1, int PageSize = 50,
        long? PlatformAccountId = null);

    public record SaleItemResponse(
        long ProductId, string Sku, string? ProductName, int Quantity, decimal UnitPrice, decimal LineTotal,
        decimal? UnitCost = null, decimal? CommissionPercent = null);

    // Issue explica por qué no hay ganancia. Commission y FixedCost solo aplican a ventas de plataforma.
    public record SaleProfitResponse(
        decimal? Cost, decimal? Commission, decimal? FixedCost,
        decimal? Profit, decimal? ProfitPercent, string? Issue);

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
        string? CancelledByName = null,
        long? PlatformAccountId = null,
        string? PlatformAccountName = null,
        string? PlatformOrderNumber = null,
        SaleProfitResponse? Profit = null);
}