using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreatePurchaseRequest(
    long SupplierId,
    PurchaseDocumentType DocumentType,
    string? DocumentNumber,
    DateOnly PurchaseDate,
    IgvMode IgvMode,
    decimal Discount,
    string? Notes,
    List<CreatePurchaseItemRequest> Items);

    public record CreatePurchaseItemRequest(long ProductId, int Quantity, decimal UnitCost);

    public record PurchaseFilterRequest(long? SupplierId, PurchaseStatus? Status, int Page = 1, int PageSize = 50);

    public record PurchaseItemResponse(long ProductId, string Sku, string? ProductName, int Quantity, decimal UnitCost);

    public record PurchaseResponse(
        long Id, long SupplierId, string DocumentType, string? DocumentNumber,
        DateOnly PurchaseDate, string IgvMode, decimal Subtotal, decimal Discount,
        decimal TaxableBase, decimal Igv, decimal Total, string? Notes,
        string Status, DateTime CreatedAt, List<PurchaseItemResponse> Items);
}