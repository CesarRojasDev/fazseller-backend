using FazSeller.Application.DTOs;
using FazSeller.Application.UseCases.Purchases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/purchases")]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseUseCases _purchaseUseCases;

        public PurchasesController(IPurchaseUseCases purchaseUseCases)
        {
            _purchaseUseCases = purchaseUseCases;
        }

        // Ajusta "companyId" al claim que tenga tu token
        private long CompanyId =>
            long.TryParse(User.FindFirst("companyId")?.Value, out var id)
                ? id
                : throw new UnauthorizedAccessException("El token no contiene la empresa.");

        [HttpGet]
        public async Task<ActionResult<PagedResponse<PurchaseResponse>>> GetAll(
            [FromQuery] PurchaseFilterRequest filter, CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetAllAsync(CompanyId, filter, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PurchaseResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetByIdAsync(id, CompanyId, ct));

        [HttpPost]
        public async Task<ActionResult<PurchaseResponse>> Create(
            [FromBody] CreatePurchaseRequest request, CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAsync(CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
        }

        [HttpPost("{id:long}/receive")]
        public async Task<ActionResult<PurchaseResponse>> Receive(long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.ReceiveAsync(id, CompanyId, ct));
    }
}