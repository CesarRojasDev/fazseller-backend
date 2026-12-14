using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyUseCases _companyUseCases;
        private readonly ICurrentUserService _currentUser;

        public CompanyController(ICompanyUseCases companyUseCases, ICurrentUserService currentUser)
        {
            _companyUseCases = companyUseCases;
            _currentUser = currentUser;
        }

        // ---------- Current user's company ----------

        [HttpGet("me")]
        public async Task<IActionResult> GetMine(CancellationToken ct)
        {
            var company = await _companyUseCases.GetByIdAsync(_currentUser.CompanyId, ct);
            return Ok(company);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> UpdateMine([FromBody] UpdateCompanyRequest request, CancellationToken ct)
        {
            var company = await _companyUseCases.UpdateAsync(_currentUser.CompanyId, request, ct);
            return Ok(company);
        }

        [HttpPut("me/invoicing")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> EnableInvoicing([FromBody] EnableInvoicingRequest request, CancellationToken ct)
        {
            var company = await _companyUseCases.EnableInvoicingAsync(_currentUser.CompanyId, request, ct);
            return Ok(company);
        }

        [HttpDelete("me/invoicing")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DisableInvoicing(CancellationToken ct)
        {
            await _companyUseCases.DisableInvoicingAsync(_currentUser.CompanyId, ct);
            return NoContent();
        }

        // ---------- FazSeller staff only ----------

        [HttpGet]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var companies = await _companyUseCases.GetAllAsync(ct);
            return Ok(companies);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var company = await _companyUseCases.GetByIdAsync(id, ct);
            return Ok(company);
        }

        [HttpGet("by-ruc")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> GetByRuc([FromQuery] string ruc, CancellationToken ct)
        {
            var company = await _companyUseCases.GetByRucAsync(ruc, ct);
            return Ok(company);
        }

        [HttpPatch("{id:long}/verify-fiscal")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> VerifyFiscalData(long id, CancellationToken ct)
        {
            var company = await _companyUseCases.VerifyFiscalDataAsync(id, ct);
            return Ok(company);
        }

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _companyUseCases.DeactivateAsync(id, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _companyUseCases.ActivateAsync(id, ct);
            return NoContent();
        }
    }
}