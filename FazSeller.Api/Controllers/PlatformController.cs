using FazSeller.Application.DTOs;
using FazSeller.Application.UseCases.Platforms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformUseCases _platformUseCases;

        public PlatformController(IPlatformUseCases platformUseCases)
        {
            _platformUseCases = platformUseCases;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var platforms = await _platformUseCases.GetAllAsync(ct);

            return Ok(platforms);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetAllActive(CancellationToken ct)
        {
            var platforms = await _platformUseCases.GetAllActiveAsync(ct);

            return Ok(platforms);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var platform = await _platformUseCases.GetByIdAsync(id, ct);

            return Ok(platform);
        }

        [HttpGet("by-code")]
        public async Task<IActionResult> GetByCode([FromQuery] string code, CancellationToken ct)
        {
            var platform = await _platformUseCases.GetByCodeAsync(code, ct);

            return Ok(platform);
        }

        [HttpPost]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Create([FromBody] CreatePlatformRequest request, CancellationToken ct)
        {
            var platform = await _platformUseCases.CreateAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = platform.Id },
                platform);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdatePlatformRequest request, CancellationToken ct)
        {
            var platform = await _platformUseCases.UpdateAsync(id, request, ct);

            return Ok(platform);
        }

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _platformUseCases.DeactivateAsync(id, ct);

            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _platformUseCases.ActivateAsync(id, ct);

            return Ok();
        }
    }
}
