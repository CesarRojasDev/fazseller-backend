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

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var subscriptions = await _subscriptionUseCases.GetAllAsync(ct);
            return Ok(subscriptions);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(subscription);
        }

        [HttpGet("by-company/{companyId:long}/active")]
        public async Task<IActionResult> GetActiveByCompany(long companyId, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.GetActiveByCompanyAsync(companyId, ct);
            return subscription is null ? NotFound() : Ok(subscription);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSubscriptionRequest request, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = subscription.Id }, subscription);
        }

        [HttpPatch("{id:long}/change-plan")]
        public async Task<IActionResult> ChangePlan(long id, [FromBody] ChangeSubscriptionPlanRequest request, CancellationToken ct)
        {
            var subscription = await _subscriptionUseCases.ChangePlanAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(subscription);
        }

        [HttpPatch("{id:long}/cancel")]
        public async Task<IActionResult> Cancel(long id, CancellationToken ct)
        {
            await _subscriptionUseCases.CancelAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _subscriptionUseCases.ActivateAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }
    }
}