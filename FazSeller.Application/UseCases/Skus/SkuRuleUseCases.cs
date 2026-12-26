using System.Globalization;
using System.Text.RegularExpressions;
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Skus
{
    public class SkuRuleUseCases : ISkuRuleUseCases
    {
        private readonly ISkuRuleRepository _skuRuleRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly ISkuGenerator _skuGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public SkuRuleUseCases(
            ISkuRuleRepository skuRuleRepository,
            ICategoryRepository categoryRepository,
            IProductRepository productRepository,
            IBrandRepository brandRepository,
            ISkuGenerator skuGenerator,
            IUnitOfWork unitOfWork)
        {
            _skuRuleRepository = skuRuleRepository;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _brandRepository = brandRepository;
            _skuGenerator = skuGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<SkuRuleResponse> GetDefaultAsync(long companyId, CancellationToken ct = default) =>
            await ToResponseAsync(await FindDefaultAsync(companyId, ct), null, ct);

        public async Task<SkuRuleResponse> UpdateDefaultAsync(
            long companyId, SaveSkuRuleRequest request, CancellationToken ct = default)
        {
            var rule = await FindDefaultAsync(companyId, ct);

            Configure(rule, request);
            await EnsureUniquePrefixAsync(rule, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(rule, null, ct);
        }

        public async Task<SkuRuleResponse> GetByCategoryAsync(long categoryId, long companyId, CancellationToken ct = default)
        {
            await EnsureCategoryAsync(categoryId, companyId, ct);
            return await ToResponseAsync(await _skuGenerator.GetRuleAsync(companyId, categoryId, ct), categoryId, ct);
        }

        public async Task<SkuRuleResponse> SaveForCategoryAsync(
            long categoryId, long companyId, SaveSkuRuleRequest request, CancellationToken ct = default)
        {
            await EnsureCategoryAsync(categoryId, companyId, ct);

            var rule = await _skuRuleRepository.GetByCategoryAsync(categoryId, companyId, ct);
            if (rule is null)
            {
                var company = await FindDefaultAsync(companyId, ct);

                rule = SkuRule.CreateForCategory(
                    companyId, categoryId,
                    request.Format ?? company.Format,
                    request.Prefix,
                    request.Separator ?? company.Separator,
                    request.Digits ?? company.Digits,
                    request.NextNumber ?? 1);
                _skuRuleRepository.Add(rule);
            }
            else
            {
                Configure(rule, request);
            }

            await EnsureUniquePrefixAsync(rule, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await ToResponseAsync(rule, categoryId, ct);
        }

        public async Task RemoveFromCategoryAsync(long categoryId, long companyId, CancellationToken ct = default)
        {
            await EnsureCategoryAsync(categoryId, companyId, ct);

            var rule = await _skuRuleRepository.GetByCategoryAsync(categoryId, companyId, ct);
            if (rule is null) return;

            _skuRuleRepository.Remove(rule);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        // Busca en los productos actuales el correlativo que la empresa ya usa: CEL-0150 -> sigue 151
        public async Task<DetectedSkuSequenceResponse> DetectSequenceAsync(
            long companyId, string? prefix, CancellationToken ct = default)
        {
            var normalized = SkuRule.NormalizePrefix(prefix);
            var skus = await _productRepository.GetSkusStartingWithAsync(companyId, normalized, ct);

            // Hasta 8 dígitos, para no confundir un código de barras con un correlativo
            var pattern = new Regex($"^{normalized}([-_./]?)([0-9]{{1,8}})$",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // Si hay varios separadores, se toma el más usado
            var sequence = skus
                .Select(sku => (Sku: sku, Match: pattern.Match(sku)))
                .Where(x => x.Match.Success)
                .Select(x => (x.Sku, Separator: x.Match.Groups[1].Value, Number: x.Match.Groups[2].Value))
                .GroupBy(x => x.Separator)
                .OrderByDescending(g => g.Count())
                    .ThenBy(g => g.Key, StringComparer.Ordinal)
                .FirstOrDefault();

            if (sequence is null)
                return new DetectedSkuSequenceResponse(false, normalized);

            var last = sequence.MaxBy(x => int.Parse(x.Number, CultureInfo.InvariantCulture));

            return new DetectedSkuSequenceResponse(
                true,
                normalized,
                last.Sku,
                sequence.Key,
                sequence.Min(x => x.Number.Length),
                int.Parse(last.Number, CultureInfo.InvariantCulture) + 1);
        }

        public async Task<NextSkuResponse> GetNextSkuAsync(
            long companyId, long categoryId, long? brandId, CancellationToken ct = default)
        {
            await EnsureCategoryAsync(categoryId, companyId, ct);

            var brand = brandId is { } id
                ? await _brandRepository.GetByIdAsync(id, companyId, ct)
                    ?? throw new NotFoundException($"La marca con ID {id} no fue encontrada.")
                : null;

            var rule = await _skuGenerator.GetRuleAsync(companyId, categoryId, ct);
            return new NextSkuResponse(await _skuGenerator.PeekAsync(rule, brand?.Code, ct));
        }

        private static void Configure(SkuRule rule, SaveSkuRuleRequest request) =>
            rule.Configure(
                request.Format ?? rule.Format,
                request.Prefix ?? rule.Prefix,
                request.Separator ?? rule.Separator,
                request.Digits ?? rule.Digits,
                request.NextNumber ?? rule.NextNumber);

        private async Task<SkuRule> FindDefaultAsync(long companyId, CancellationToken ct) =>
            await _skuRuleRepository.GetDefaultAsync(companyId, ct)
                ?? throw new NotFoundException("La empresa no tiene una regla de SKU por defecto.");

        private async Task EnsureCategoryAsync(long categoryId, long companyId, CancellationToken ct)
        {
            if (await _categoryRepository.GetByIdAsync(categoryId, companyId, ct) is null)
                throw new NotFoundException($"La categoría con ID {categoryId} no fue encontrada.");
        }

        private async Task EnsureUniquePrefixAsync(SkuRule rule, CancellationToken ct)
        {
            if (rule.Prefix is not null
                && await _skuRuleRepository.ExistsPrefixAsync(rule.CompanyId, rule.Prefix, rule.Id, ct))
                throw new ConflictException($"El prefijo '{rule.Prefix}' ya se usa en otra categoría o en la regla de la empresa.");
        }

        private async Task<SkuRuleResponse> ToResponseAsync(SkuRule rule, long? categoryId, CancellationToken ct) =>
            new(categoryId,
                categoryId is not null && rule.CategoryId is null,
                rule.Format.ToString(),
                rule.Prefix,
                rule.Separator,
                rule.Digits,
                rule.NextNumber,
                await _skuGenerator.PeekAsync(rule, null, ct));
    }
}
