using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.PlatformPricing
{
    public class PlatformPricingRuleUseCases : IPlatformPricingRuleUseCases
    {
        private const string RuleChanged = "Cambió la regla de comisión o margen";

        private readonly IPlatformPricingRuleRepository _pricingRuleRepository;
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IListingPricingService _listingPricing;
        private readonly IUnitOfWork _unitOfWork;

        public PlatformPricingRuleUseCases(
            IPlatformPricingRuleRepository pricingRuleRepository,
            IPlatformAccountRepository platformAccountRepository,
            ICategoryRepository categoryRepository,
            IListingPricingService listingPricing,
            IUnitOfWork unitOfWork)
        {
            _pricingRuleRepository = pricingRuleRepository;
            _platformAccountRepository = platformAccountRepository;
            _categoryRepository = categoryRepository;
            _listingPricing = listingPricing;
            _unitOfWork = unitOfWork;
        }

        public async Task<PlatformPricingRulesResponse> GetAllAsync(
            long platformAccountId, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindRulesAsync(platformAccountId, companyId, ct));

        public async Task<PlatformPricingRulesResponse> SaveAsync(
            long platformAccountId, long? categoryId, long companyId,
            SavePlatformPricingRuleRequest request, CancellationToken ct = default)
        {
            var rules = await FindRulesAsync(platformAccountId, companyId, ct);

            if (categoryId is { } id && await _categoryRepository.GetByIdAsync(id, companyId, ct) is null)
                throw new NotFoundException($"La categoría con ID {id} no fue encontrada.");

            var rule = rules.FirstOrDefault(r => r.CategoryId == categoryId);
            if (rule is null)
            {
                rule = PlatformPricingRule.Create(
                    companyId, platformAccountId, categoryId, request.CommissionPercent, request.MarginPercent);
                _pricingRuleRepository.Add(rule);
                rules.Add(rule);
            }
            else
            {
                rule.Configure(request.CommissionPercent, request.MarginPercent);
            }

            // Un cambio en la regla general también puede dejar inválida a una categoría que hereda de ella
            var general = rules.FirstOrDefault(r => r.CategoryId is null);
            foreach (var r in rules)
                PlatformPricingRule.EnsureSum(
                    r.CommissionPercent ?? general?.CommissionPercent,
                    r.MarginPercent ?? general?.MarginPercent);

            await SaveAndRefreshAsync(platformAccountId, companyId, ct);

            return await GetAllAsync(platformAccountId, companyId, ct);
        }

        public async Task RemoveFromCategoryAsync(
            long platformAccountId, long categoryId, long companyId, CancellationToken ct = default)
        {
            var rules = await FindRulesAsync(platformAccountId, companyId, ct);

            var rule = rules.FirstOrDefault(r => r.CategoryId == categoryId);
            if (rule is null) return;

            _pricingRuleRepository.Remove(rule);
            await SaveAndRefreshAsync(platformAccountId, companyId, ct);
        }

        // Primero se guarda la regla, para que el recálculo ya la encuentre. Si algo falla, se revierte todo.
        private Task SaveAndRefreshAsync(long platformAccountId, long companyId, CancellationToken ct) =>
            _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _unitOfWork.SaveChangesAsync(ct);
                await _listingPricing.RefreshByAccountAsync(companyId, platformAccountId, RuleChanged, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }, ct);

        private async Task<List<PlatformPricingRule>> FindRulesAsync(
            long platformAccountId, long companyId, CancellationToken ct)
        {
            if (await _platformAccountRepository.GetByIdAsync(platformAccountId, companyId, ct) is null)
                throw new NotFoundException($"La cuenta de plataforma con ID {platformAccountId} no fue encontrada.");

            return await _pricingRuleRepository.GetByAccountsAsync(companyId, [platformAccountId], ct);
        }

        private static PlatformPricingRulesResponse MapToResponse(List<PlatformPricingRule> rules)
        {
            var general = rules.FirstOrDefault(r => r.CategoryId is null);

            PlatformPricingRuleResponse Map(PlatformPricingRule r) =>
                new(r.CategoryId, r.Category?.Name, r.CommissionPercent, r.MarginPercent,
                    r.CommissionPercent ?? general?.CommissionPercent,
                    r.MarginPercent ?? general?.MarginPercent);

            return new PlatformPricingRulesResponse(
                general is null ? null : Map(general),
                rules.Where(r => r.CategoryId is not null)
                    .OrderBy(r => r.Category!.Name)
                    .Select(Map)
                    .ToList());
        }
    }
}
