using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Skus
{
    public class SkuGenerator : ISkuGenerator
    {
        private readonly ISkuRuleRepository _skuRuleRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICompanyRepository _companyRepository;

        public SkuGenerator(
            ISkuRuleRepository skuRuleRepository,
            IProductRepository productRepository,
            ICompanyRepository companyRepository)
        {
            _skuRuleRepository = skuRuleRepository;
            _productRepository = productRepository;
            _companyRepository = companyRepository;
        }

        public async Task<SkuRule> GetRuleAsync(long companyId, long categoryId, CancellationToken ct = default) =>
            await _skuRuleRepository.GetByCategoryAsync(categoryId, companyId, ct)
                ?? await _skuRuleRepository.GetDefaultAsync(companyId, ct)
                ?? throw new NotFoundException("La empresa no tiene una regla de SKU por defecto.");

        public async Task<string> PeekAsync(SkuRule rule, string? productName = null, CancellationToken ct = default) =>
            (await FindFreeAsync(rule, rule.NextNumber, [productName], null, ct)).Skus[0];

        public async Task<IReadOnlyList<string>> TakeAsync(
            SkuRule rule, IReadOnlyList<string?> productNames,
            IEnumerable<string>? reservedSkus = null, CancellationToken ct = default)
        {
            var number = await _skuRuleRepository.LockNextNumberAsync(rule.Id, rule.CompanyId, ct);
            var (skus, nextNumber) = await FindFreeAsync(rule, number, productNames, reservedSkus, ct);
            await _skuRuleRepository.SetNextNumberAsync(rule.Id, rule.CompanyId, nextNumber, ct);

            return skus;
        }

        // Avanza desde el número indicado y salta los SKU que la empresa ya usa
        private async Task<(List<string> Skus, int NextNumber)> FindFreeAsync(
            SkuRule rule, int number, IReadOnlyList<string?> productNames,
            IEnumerable<string>? reservedSkus, CancellationToken ct)
        {
            var used = new HashSet<string>(
                await _productRepository.GetSkusStartingWithAsync(rule.CompanyId, rule.Prefix ?? string.Empty, ct),
                StringComparer.OrdinalIgnoreCase);
            used.UnionWith(reservedSkus ?? []);

            var year = await GetCompanyYearAsync(rule.CompanyId, ct);
            var skus = new List<string>(productNames.Count);

            foreach (var name in productNames)
            {
                string sku;
                do
                {
                    if (number >= SkuRule.MaxNextNumber)
                        throw new ConflictException("La numeración de SKU llegó a su límite. Configura otro prefijo o próximo número.");

                    sku = rule.BuildSku(number++, name, year);
                }
                while (!used.Add(sku));

                skus.Add(sku);
            }

            return (skus, number);
        }

        private async Task<int> GetCompanyYearAsync(long companyId, CancellationToken ct)
        {
            var company = await _companyRepository.GetByIdAsync(companyId, ct);

            return company is not null && TimeZoneInfo.TryFindSystemTimeZoneById(company.TimeZone, out var zone)
                ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone).Year
                : DateTime.UtcNow.Year;
        }
    }
}
