namespace FazSeller.Application.DTOs
{
    public record CreateCategoryRequest(string Name);

    public record UpdateCategoryRequest(string Name);

    public record CategoryResponse(long Id, string Name, bool IsDefault, bool IsActive);
}
