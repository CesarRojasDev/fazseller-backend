using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.PlatformPricing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/PlatformAccount/{platformAccountId:long}/pricing-rules")]
    public class PlatformPricingRulesController : ControllerBase
    {
        private readonly IPlatformPricingRuleUseCases _pricingRuleUseCases;
        private readonly ICurrentUserService _currentUser;

        public PlatformPricingRulesController(
            IPlatformPricingRuleUseCases pricingRuleUseCases, ICurrentUserService currentUser)
        {
            _pricingRuleUseCases = pricingRuleUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<PlatformPricingRulesResponse>> GetAll(
            long platformAccountId, CancellationToken ct) =>
            Ok(await _pricingRuleUseCases.GetAllAsync(platformAccountId, _currentUser.CompanyId, ct));

        [HttpPut("default")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<PlatformPricingRulesResponse>> SaveDefault(
            long platformAccountId, [FromBody] SavePlatformPricingRuleRequest request, CancellationToken ct) =>
            Ok(await _pricingRuleUseCases.SaveAsync(platformAccountId, null, _currentUser.CompanyId, request, ct));

        [HttpPut("categories/{categoryId:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<PlatformPricingRulesResponse>> SaveForCategory(
            long platformAccountId, long categoryId,
            [FromBody] SavePlatformPricingRuleRequest request, CancellationToken ct) =>
            Ok(await _pricingRuleUseCases.SaveAsync(platformAccountId, categoryId, _currentUser.CompanyId, request, ct));

        // La categoría vuelve a usar la regla general de la cuenta
        [HttpDelete("categories/{categoryId:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> RemoveFromCategory(
            long platformAccountId, long categoryId, CancellationToken ct)
        {
            await _pricingRuleUseCases.RemoveFromCategoryAsync(
                platformAccountId, categoryId, _currentUser.CompanyId, ct);
            return NoContent();
        }
    }
}
