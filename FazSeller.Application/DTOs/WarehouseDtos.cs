namespace FazSeller.Application.DTOs
{
    public record CreateWarehouseRequest(string Name, string? Address, bool IsDefault = false);

    public record UpdateWarehouseRequest(string Name, string? Address);

    public record WarehouseResponse(
        long Id, string Name, string? Address, bool IsDefault, bool IsActive);
}