using FazSeller.Application.DTOs;
using FazSeller.Application.UseCases.Planes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlanController : ControllerBase
    {
        private readonly IPlanUseCases _planUseCases;

        public PlanController(IPlanUseCases planUseCases)
        {
            _planUseCases = planUseCases;
        }

        // ---------- Any authenticated user ----------

        // Agrega [AllowAnonymous] si tendrás una página pública de precios
        [HttpGet("active")]
        public async Task<IActionResult> GetAllActive(CancellationToken ct)
        {
            var plans = await _planUseCases.GetAllActiveAsync(ct);
            return Ok(plans);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var plan = await _planUseCases.GetByIdAsync(id, ct);
            return Ok(plan);
        }

        [HttpGet("by-code")]
        public async Task<IActionResult> GetByCode([FromQuery] string code, CancellationToken ct)
        {
            var plan = await _planUseCases.GetByCodeAsync(code, ct);
            return Ok(plan);
        }

        // ---------- FazSeller staff only ----------

        [HttpGet]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var plans = await _planUseCases.GetAllAsync(ct);
            return Ok(plans);
        }

        [HttpPost]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Create([FromBody] CreatePlanRequest request, CancellationToken ct)
        {
            var plan = await _planUseCases.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = plan.Id }, plan);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdatePlanRequest request, CancellationToken ct)
        {
            var plan = await _planUseCases.UpdateAsync(id, request, ct);
            return Ok(plan);
        }

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _planUseCases.DeactivateAsync(id, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _planUseCases.ActivateAsync(id, ct);
            return NoContent();
        }
    }
}