using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Skus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/sku-rules")]
    public class SkuRulesController : ControllerBase
    {
        private readonly ISkuRuleUseCases _skuRuleUseCases;
        private readonly ICurrentUserService _currentUser;

        public SkuRulesController(ISkuRuleUseCases skuRuleUseCases, ICurrentUserService currentUser)
        {
            _skuRuleUseCases = skuRuleUseCases;
            _currentUser = currentUser;
        }

        // Siguiente SKU de una categoría y marca, para mostrarlo en el formulario. No lo reserva.
        [HttpGet("next")]
        public async Task<ActionResult<NextSkuResponse>> GetNext(
            [FromQuery] long categoryId, [FromQuery] long? brandId, CancellationToken ct) =>
            Ok(await _skuRuleUseCases.GetNextSkuAsync(_currentUser.CompanyId, categoryId, brandId, ct));

        // Correlativo que la empresa ya usa con un prefijo
        [HttpGet("detect")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<DetectedSkuSequenceResponse>> Detect(
            [FromQuery] string? prefix, CancellationToken ct) =>
            Ok(await _skuRuleUseCases.DetectSequenceAsync(_currentUser.CompanyId, prefix, ct));

        [HttpGet("default")]
        public async Task<ActionResult<SkuRuleResponse>> GetDefault(CancellationToken ct) =>
            Ok(await _skuRuleUseCases.GetDefaultAsync(_currentUser.CompanyId, ct));

        [HttpPut("default")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<SkuRuleResponse>> UpdateDefault(
            [FromBody] SaveSkuRuleRequest request, CancellationToken ct) =>
            Ok(await _skuRuleUseCases.UpdateDefaultAsync(_currentUser.CompanyId, request, ct));

        [HttpGet("categories/{categoryId:long}")]
        public async Task<ActionResult<SkuRuleResponse>> GetByCategory(long categoryId, CancellationToken ct) =>
            Ok(await _skuRuleUseCases.GetByCategoryAsync(categoryId, _currentUser.CompanyId, ct));

        [HttpPut("categories/{categoryId:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<SkuRuleResponse>> SaveForCategory(
            long categoryId, [FromBody] SaveSkuRuleRequest request, CancellationToken ct) =>
            Ok(await _skuRuleUseCases.SaveForCategoryAsync(categoryId, _currentUser.CompanyId, request, ct));

        // La categoría vuelve a usar la regla de la empresa
        [HttpDelete("categories/{categoryId:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> RemoveFromCategory(long categoryId, CancellationToken ct)
        {
            await _skuRuleUseCases.RemoveFromCategoryAsync(categoryId, _currentUser.CompanyId, ct);
            return NoContent();
        }
    }
}
