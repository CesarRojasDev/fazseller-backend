using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryUseCases _categoryUseCases;
        private readonly ICurrentUserService _currentUser;

        public CategoriesController(ICategoryUseCases categoryUseCases, ICurrentUserService currentUser)
        {
            _categoryUseCases = categoryUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryResponse>>> GetAll(
            [FromQuery] bool includeInactive, CancellationToken ct) =>
            Ok(await _categoryUseCases.GetAllAsync(_currentUser.CompanyId, includeInactive, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CategoryResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _categoryUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct));

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CategoryResponse>> Create(
            [FromBody] CreateCategoryRequest request, CancellationToken ct)
        {
            var category = await _categoryUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CategoryResponse>> Update(
            long id, [FromBody] UpdateCategoryRequest request, CancellationToken ct) =>
            Ok(await _categoryUseCases.UpdateAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CategoryResponse>> Activate(long id, CancellationToken ct) =>
            Ok(await _categoryUseCases.ActivateAsync(id, _currentUser.CompanyId, ct));

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<CategoryResponse>> Deactivate(long id, CancellationToken ct) =>
            Ok(await _categoryUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct));
    }
}
