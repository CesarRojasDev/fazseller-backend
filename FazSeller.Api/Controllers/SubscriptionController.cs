using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Subscriptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionUseCases _subscriptionUseCases;
        private readonly ICurrentUserService _currentUser;

        public SubscriptionController(ISubscriptionUseCases subscriptionUseCases, ICurrentUserService currentUser)
        {
            _subscriptionUseCases = subscriptionUseCases;
            _currentUser = currentUser;
        }

        // ───────────── CLIENTE (solo su empresa) ─────────────

        [HttpGet("me/history")]
        public async Task<IActionResult> GetMyHistory(CancellationToken ct) =>
            Ok(await _subscriptionUseCases.GetByCompanyAsync(_currentUser.CompanyId, ct));

        [HttpGet("usage")]
        public async Task<IActionResult> GetUsage(CancellationToken ct) =>
            Ok(await _subscriptionUseCases.GetUsageAsync(_currentUser.CompanyId, ct));

        [HttpGet("me/active")]
        public async Task<IActionResult> GetMyActive(CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.GetActiveByCompanyAsync(_currentUser.CompanyId, ct);
            return subscription is null ? NotFound() : Ok(subscription);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(subscription);
        }

        [Authorize(Roles = "Owner")]
        [HttpPatch("{id:long}/cancel")]
        public async Task<IActionResult> Cancel(long id, CancellationToken ct)
        {
            await _subscriptionUseCases.CancelAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        // ───────────── SOLO DESARROLLO ─────────────

        [Authorize(Roles = "Owner")]
        [HttpPost("me/test-plan")]
        public async Task<IActionResult> TestPlan([FromBody] ChangeSubscriptionPlanRequest request,
            [FromServices] IWebHostEnvironment env, CancellationToken ct)
        {
            if (!env.IsDevelopment()) return NotFound();

            var companyId = _currentUser.CompanyId;
            var active = await _subscriptionUseCases.GetActiveByCompanyAsync(companyId, ct);

            var result = active is null
                ? await _subscriptionUseCases.CreateAsync(companyId, new CreateSubscriptionRequest(request.PlanId, request.BillingCycle), ct)
                : await _subscriptionUseCases.ChangePlanAsync(active.Id, companyId, request, ct);

            return Ok(result);
        }

        // ───────────── ADMIN DE LA PLATAFORMA ─────────────

        [Authorize(Roles = "PlatformAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var subscriptions = await _subscriptionUseCases.GetAllAsync(ct);
            return Ok(subscriptions);
        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpGet("by-company/{companyId:long}/active")]
        public async Task<IActionResult> GetActiveByCompany(long companyId, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.GetActiveByCompanyAsync(companyId, ct);
            return subscription is null ? NotFound() : Ok(subscription);
        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] long companyId, [FromBody] CreateSubscriptionRequest request, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.CreateAsync(companyId, request, ct);
            return Ok(subscription);
        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpPatch("{id:long}/change-plan")]
        public async Task<IActionResult> ChangePlan(long id, [FromQuery] long companyId, [FromBody] ChangeSubscriptionPlanRequest request, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.ChangePlanAsync(id, companyId, request, ct);
            return Ok(subscription);
        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, [FromQuery] long companyId, CancellationToken ct)
        {
            await _subscriptionUseCases.ActivateAsync(id, companyId, ct);
            return NoContent();
        }
    }
}