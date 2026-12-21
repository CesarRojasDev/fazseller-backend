using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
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
        private readonly ICurrentUserService _currentUser;

        public PurchasesController(
            IPurchaseUseCases purchaseUseCases,
            ICurrentUserService currentUser)
        {
            _purchaseUseCases = purchaseUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponse<PurchaseResponse>>> GetAll(
            [FromQuery] PurchaseFilterRequest filter,
            CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetAllAsync(
                _currentUser.CompanyId, filter, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PurchaseResponse>> GetById(
            long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetByIdAsync(
                id, _currentUser.CompanyId, ct));

        [HttpPost]
        public async Task<ActionResult<PurchaseResponse>> CreateAsDraft(
            [FromBody] CreatePurchaseRequest request,
            CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAsDraftAsync(
                _currentUser.CompanyId, request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = purchase.Id },
                purchase);
        }

        [HttpPost("receive")]
        public async Task<ActionResult<PurchaseResponse>> CreateAndReceive(
            [FromBody] CreatePurchaseRequest request,
            CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAndReceiveAsync(
                _currentUser.CompanyId, request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = purchase.Id },
                purchase);
        }

        [HttpPost("{id:long}/receive")]
        public async Task<ActionResult<PurchaseResponse>> Receive(
            long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.ReceiveAsync(
                id, _currentUser.CompanyId, ct));
    }
}