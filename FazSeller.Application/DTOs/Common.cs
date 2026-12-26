namespace FazSeller.Application.DTOs
{
    public record PaginationRequest(
        int Page = 1,
        int PageSize = 50);

    public record ProductFilterRequest(
        string? Sku = null,
        string? Name = null,
        bool? IsActive = null,
        long? CategoryId = null,
        long? BrandId = null,
        int Page = 1,
        int PageSize = 50)
    {
        public PaginationRequest ToPagination() => new(Page, PageSize);
    }

    public record PagedResponse<T>(
        IReadOnlyList<T> Items,
        int Page,
        int PageSize,
        int TotalItems,
        int TotalPages);
}