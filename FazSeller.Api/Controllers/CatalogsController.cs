using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Catalogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/catalogs")]
    public class CatalogsController : ControllerBase
    {
        private readonly ICatalogUseCases _catalogUseCases;
        private readonly ICurrentUserService _currentUser;

        public CatalogsController(ICatalogUseCases catalogUseCases, ICurrentUserService currentUser)
        {
            _catalogUseCases = catalogUseCases;
            _currentUser = currentUser;
        }

        // Incluye las plantillas bloqueadas, para mostrar qué se obtiene al mejorar de plan
        [HttpGet("templates")]
        public async Task<ActionResult<List<CatalogTemplateResponse>>> GetTemplates(CancellationToken ct) =>
            Ok(await _catalogUseCases.GetTemplatesAsync(_currentUser.CompanyId, ct));

        [HttpGet("usage")]
        public async Task<ActionResult<CatalogUsageResponse>> GetUsage(CancellationToken ct) =>
            Ok(await _catalogUseCases.GetUsageAsync(_currentUser.CompanyId, ct));

        [HttpGet]
        public async Task<ActionResult<List<CatalogResponse>>> GetAll(CancellationToken ct) =>
            Ok(await _catalogUseCases.GetAllAsync(_currentUser.CompanyId, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CatalogResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _catalogUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct));

        [HttpGet("{id:long}/generations")]
        public async Task<ActionResult<List<CatalogGenerationResponse>>> GetGenerations(long id, CancellationToken ct) =>
            Ok(await _catalogUseCases.GetGenerationsAsync(id, _currentUser.CompanyId, ct));

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CatalogResponse>> Create(
            [FromBody] SaveCatalogRequest request, CancellationToken ct)
        {
            var catalog = await _catalogUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = catalog.Id }, catalog);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CatalogResponse>> Update(
            long id, [FromBody] SaveCatalogRequest request, CancellationToken ct) =>
            Ok(await _catalogUseCases.UpdateAsync(id, _currentUser.CompanyId, request, ct));

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct)
        {
            await _catalogUseCases.DeleteAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        // Genera el PDF con los precios y productos actuales. Cuenta para el límite mensual del plan.
        [HttpPost("{id:long}/generate")]
        public async Task<IActionResult> Generate(long id, CancellationToken ct)
        {
            var file = await _catalogUseCases.GenerateAsync(id, _currentUser.CompanyId, _currentUser.UserId, ct);
            return File(file.Content, "application/pdf", file.FileName);
        }
    }
}
