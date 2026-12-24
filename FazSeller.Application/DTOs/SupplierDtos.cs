using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record SupplierRequest(
        string Name,
        IdentityDocumentType? DocumentType = null,
        string? DocumentNumber = null,
        string? Address = null,
        string? Phone = null,
        string? Email = null,
        string? ContactName = null);

    public record SupplierResponse(
        long Id,
        string Name,
        IdentityDocumentType? DocumentType,
        string? DocumentNumber,
        string? Address,
        string? Phone,
        string? Email,
        string? ContactName,
        bool IsActive);
}