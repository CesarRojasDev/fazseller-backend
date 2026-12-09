using FazSeller.Application.DTOs;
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

        public CompanyController(ICompanyUseCases companyUseCases)
        {
            _companyUseCases = companyUseCases;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var companies = await _companyUseCases.GetAllAsync(ct);

            return Ok(companies);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id,CancellationToken ct)
        {
            var company = await _companyUseCases.GetByIdAsync(id, ct);

            return Ok(company);
        }

        [HttpGet("by-ruc")]
        public async Task<IActionResult> GetByRuc([FromQuery] string ruc, CancellationToken ct)
        {
            var company = await _companyUseCases.GetByRucAsync(ruc, ct);

            return Ok(company);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyRequest request, CancellationToken ct)
        {
            var company = await _companyUseCases.CreateAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = company.Id },
                company);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateCompanyRequest request, CancellationToken ct)
        {
            var company = await _companyUseCases.UpdateAsync(id, request, ct);

            return Ok(company);
        }

        [HttpPatch("{id:long}/deactivate")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _companyUseCases.DeactivateAsync(id, ct);

            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _companyUseCases.ActivateAsync(id, ct);

            return Ok();
        }
    }
}