using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Skus
{
    public interface ISkuGenerator
    {
        // Regla de la categoría o, si no tiene, la de la empresa
        Task<SkuRule> GetRuleAsync(long companyId, long categoryId, CancellationToken ct = default);

        // Vista previa: no reserva el número
        Task<string> PeekAsync(SkuRule rule, string? productName = null, CancellationToken ct = default);

        // Asigna un SKU por cada nombre, en el mismo orden. Debe llamarse dentro de una transacción.
        Task<IReadOnlyList<string>> TakeAsync(
            SkuRule rule, IReadOnlyList<string?> productNames,
            IEnumerable<string>? reservedSkus = null, CancellationToken ct = default);
    }
}
