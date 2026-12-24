using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Purchases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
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
            [FromQuery] PurchaseFilterRequest filter, CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetAllAsync(_currentUser.CompanyId, filter, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PurchaseResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct));

        // Guardar como borrador
        [HttpPost]
        public async Task<ActionResult<PurchaseResponse>> CreateAsDraft(
            [FromBody] CreatePurchaseRequest request, CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAsDraftAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
        }

        // Comprar ahora y recibir después
        [HttpPost("order")]
        public async Task<ActionResult<PurchaseResponse>> CreateAsOrdered(
            [FromBody] CreatePurchaseRequest request, CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAsOrderedAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
        }

        // Comprar y recibir en el momento
        [HttpPost("receive")]
        public async Task<ActionResult<PurchaseResponse>> CreateAndReceive(
            [FromBody] CreatePurchaseRequest request, CancellationToken ct)
        {
            var purchase = await _purchaseUseCases.CreateAndReceiveAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
        }

        // Pasar un borrador a pedido
        [HttpPost("{id:long}/order")]
        public async Task<ActionResult<PurchaseResponse>> Order(long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.OrderAsync(id, _currentUser.CompanyId, ct));

        // El cuerpo es opcional: sirve para registrar el número de factura o boleta al recibir
        [HttpPost("{id:long}/receive")]
        public async Task<ActionResult<PurchaseResponse>> Receive(
            long id,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ReceivePurchaseRequest? request,
            CancellationToken ct) =>
            Ok(await _purchaseUseCases.ReceiveAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPut("{id:long}/shipping")]
        public async Task<ActionResult<PurchaseResponse>> UpdateShipping(
            long id, [FromBody] UpdateShippingRequest request, CancellationToken ct) =>
            Ok(await _purchaseUseCases.UpdateShippingAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPost("{id:long}/payments")]
        public async Task<ActionResult<PurchaseResponse>> AddPayment(
            long id, [FromBody] PurchasePaymentRequest request, CancellationToken ct) =>
            Ok(await _purchaseUseCases.AddPaymentAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPatch("{id:long}/cancel")]
        public async Task<ActionResult<PurchaseResponse>> Cancel(long id, CancellationToken ct) =>
            Ok(await _purchaseUseCases.CancelAsync(id, _currentUser.CompanyId, ct));
    }
}