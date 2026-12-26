using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.PlatformAccounts;
using FazSeller.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlatformAccountController : ControllerBase
    {
        private readonly IPlatformAccountUseCases _platformAccountUseCases;
        private readonly ICurrentUserService _currentUser;

        public PlatformAccountController(IPlatformAccountUseCases platformAccountUseCases, ICurrentUserService currentUser)
        {
            _platformAccountUseCases = platformAccountUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var accounts = await _platformAccountUseCases.GetByCompanyIdAsync(_currentUser.CompanyId, ct);
            return Ok(accounts);
        }

        // Solo el personal de FazSeller puede consultar otra empresa
        [HttpGet("by-company/{companyId:long}")]
        public async Task<IActionResult> GetByCompany(long companyId, CancellationToken ct)
        {
            if (companyId != _currentUser.CompanyId && _currentUser.Role != UserRole.PlatformAdmin)
                return Forbid();

            var accounts = await _platformAccountUseCases.GetByCompanyIdAsync(companyId, ct);
            return Ok(accounts);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var account = await _platformAccountUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlatformAccountRequest request, CancellationToken ct)
        {
            var account = await _platformAccountUseCases.CreateAsync(_currentUser.CompanyId,request, ct);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpPut("{id:long}/credentials")]
        public async Task<IActionResult> UpdateCredentials(long id, [FromBody] UpdatePlatformAccountCredentialsRequest request, CancellationToken ct)
        {
            var account = await _platformAccountUseCases.UpdateCredentialsAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(account);
        }

        [HttpPatch("{id:long}/rename")]
        public async Task<IActionResult> Rename(long id, [FromBody] RenamePlatformAccountRequest request, CancellationToken ct)
        {
            var account = await _platformAccountUseCases.RenameAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(account);
        }

        // RUC, almacén, costo fijo y redondeo
        [HttpPut("{id:long}/settings")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> UpdateSettings(long id, [FromBody] UpdatePlatformAccountSettingsRequest request, CancellationToken ct)
        {
            var account = await _platformAccountUseCases.UpdateSettingsAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(account);
        }

        [HttpPatch("{id:long}/deactivate")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _platformAccountUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _platformAccountUseCases.ActivateAsync(id, _currentUser.CompanyId, ct);
            return Ok();
        }
    }
}