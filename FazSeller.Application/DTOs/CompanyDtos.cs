
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreateCompanyRequest(
        string Name,
        string Ruc,
        string? Phone = null,
        string? Email = null
    );

    public record UpdateCompanyRequest(
        string Name,
        string? Phone = null,
        string? Email = null,
        string? LegalName = null,
        string? Address = null,
        string? City = null,
        string? Country = null,
        string? LogoUrl = null,
        string? Website = null,
        string? TimeZone = null,
        Currency? Currency = null
    );

    public record CompanyResponse(
        long Id,
        string Name,
        string Ruc,
        string? LegalName,
        string? Phone,
        string? Email,
        string? Address,
        string? City,
        string? Country,
        string? LogoUrl,
        string? Website,
        string TimeZone,
        Currency Currency,
        bool IsActive
    );
}