namespace FazSeller.Application.DTOs
{
    public record SupplierRequest(string Name, string? DocumentNumber);
    public record SupplierResponse(long Id, string Name, string? DocumentNumber);
}