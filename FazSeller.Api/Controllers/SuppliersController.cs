using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Supplies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    [Authorize(Roles = "Owner,Admin")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierUseCases _useCases;
        private readonly ICurrentUserService _user;

        public SuppliersController(ISupplierUseCases useCases, ICurrentUserService user)
        {
            _useCases = useCases;
            _user = user;
        }

        [HttpPatch("{id:long}/active")]
        public async Task<IActionResult> SetActive(long id, [FromBody] bool isActive, CancellationToken ct)
        {
            await _useCases.SetActiveAsync(id, _user.CompanyId, isActive, ct);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct) =>
            Ok(await _useCases.GetAllAsync(_user.CompanyId, ct));

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct) =>
            Ok(await _useCases.GetByIdAsync(id, _user.CompanyId, ct));

        [HttpPost]
        public async Task<IActionResult> Create(SupplierRequest request, CancellationToken ct) =>
            Ok(await _useCases.CreateAsync(_user.CompanyId, request, ct));

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, SupplierRequest request, CancellationToken ct) =>
            Ok(await _useCases.UpdateAsync(id, _user.CompanyId, request, ct));

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct)
        {
            await _useCases.DeleteAsync(id, _user.CompanyId, ct);
            return NoContent();
        }
    }
}