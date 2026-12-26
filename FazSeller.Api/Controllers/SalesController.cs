using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Sales;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/sales")]
    [ApiController]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly ISaleUseCases _saleUseCases;
        private readonly ICurrentUserService _currentUser;

        public SalesController(ISaleUseCases saleUseCases, ICurrentUserService currentUser)
        {
            _saleUseCases = saleUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SaleFilterRequest filter, CancellationToken ct)
        {
            var result = await _saleUseCases.GetAllAsync(_currentUser.CompanyId, filter, ct);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var sale = await _saleUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(sale);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSaleRequest request, CancellationToken ct)
        {
            var sale = await _saleUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
        }

        // Comisión y costo fijo que cobró la plataforma, si no coinciden con los calculados
        [HttpPatch("{id:long}/platform-fees")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> AdjustPlatformFees(long id, [FromBody] AdjustPlatformFeesRequest request, CancellationToken ct)
        {
            var sale = await _saleUseCases.AdjustPlatformFeesAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(sale);
        }

        [HttpPost("{id:long}/cancel")]
        public async Task<IActionResult> Cancel(long id, [FromBody] CancelSaleRequest request, CancellationToken ct)
        {
            var sale = await _saleUseCases.CancelAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(sale);
        }
    }
}