using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Brands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/brands")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandUseCases _brandUseCases;
        private readonly ICurrentUserService _currentUser;

        public BrandsController(IBrandUseCases brandUseCases, ICurrentUserService currentUser)
        {
            _brandUseCases = brandUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<List<BrandResponse>>> GetAll(
            [FromQuery] bool includeInactive, CancellationToken ct) =>
            Ok(await _brandUseCases.GetAllAsync(_currentUser.CompanyId, includeInactive, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<BrandResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _brandUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct));

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<BrandResponse>> Create(
            [FromBody] CreateBrandRequest request, CancellationToken ct)
        {
            var brand = await _brandUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<BrandResponse>> Update(
            long id, [FromBody] UpdateBrandRequest request, CancellationToken ct) =>
            Ok(await _brandUseCases.UpdateAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<BrandResponse>> Activate(long id, CancellationToken ct) =>
            Ok(await _brandUseCases.ActivateAsync(id, _currentUser.CompanyId, ct));

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<BrandResponse>> Deactivate(long id, CancellationToken ct) =>
            Ok(await _brandUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct));
    }
}
