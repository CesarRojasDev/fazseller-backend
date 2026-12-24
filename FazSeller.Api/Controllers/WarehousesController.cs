using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Warehouses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Owner,Admin,Operator")]
    [Route("api/warehouses")]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseUseCases _warehouseUseCases;
        private readonly ICurrentUserService _currentUser;

        public WarehousesController(IWarehouseUseCases warehouseUseCases, ICurrentUserService currentUser)
        {
            _warehouseUseCases = warehouseUseCases;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<List<WarehouseResponse>>> GetAll(
            [FromQuery] bool includeInactive, CancellationToken ct) =>
            Ok(await _warehouseUseCases.GetAllAsync(_currentUser.CompanyId, includeInactive, ct));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<WarehouseResponse>> GetById(long id, CancellationToken ct) =>
            Ok(await _warehouseUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct));

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<WarehouseResponse>> Create(
            [FromBody] CreateWarehouseRequest request, CancellationToken ct)
        {
            var warehouse = await _warehouseUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = warehouse.Id }, warehouse);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<WarehouseResponse>> Update(
            long id, [FromBody] UpdateWarehouseRequest request, CancellationToken ct) =>
            Ok(await _warehouseUseCases.UpdateAsync(id, _currentUser.CompanyId, request, ct));

        [HttpPatch("{id:long}/default")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<WarehouseResponse>> SetDefault(long id, CancellationToken ct) =>
            Ok(await _warehouseUseCases.SetDefaultAsync(id, _currentUser.CompanyId, ct));

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<WarehouseResponse>> Activate(long id, CancellationToken ct) =>
            Ok(await _warehouseUseCases.ActivateAsync(id, _currentUser.CompanyId, ct));

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<ActionResult<WarehouseResponse>> Deactivate(long id, CancellationToken ct) =>
            Ok(await _warehouseUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct));
    }
}