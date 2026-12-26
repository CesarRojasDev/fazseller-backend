using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreateCategoryRequest(string Name);

    public record UpdateCategoryRequest(string Name);

    public record CategoryResponse(long Id, string Name, bool IsDefault, bool IsActive,
        List<CategoryAttributeDto> Attributes);

    // Key la asigna el sistema: se omite en un atributo nuevo y se envía igual en uno que ya existe
    public record CategoryAttributeDto(
        string? Key,
        string Label,
        AttributeType Type,
        IReadOnlyList<string>? Options = null,
        int? MaxLength = null,
        string? Unit = null);

    public record SaveCategoryAttributesRequest(List<CategoryAttributeDto> Attributes);

    public record AddAttributeOptionRequest(string Option);
}
