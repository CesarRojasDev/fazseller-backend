using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserUseCases _userUseCases;
        private readonly ICurrentUserService _currentUser;

        public UserController(IUserUseCases userUseCases, ICurrentUserService currentUser)
        {
            _userUseCases = userUseCases;
            _currentUser = currentUser;
        }

        // ---------- Any authenticated user ----------
        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMine([FromBody] UpdateUserRequest request, CancellationToken ct)
        {
            var user = await _userUseCases.UpdateAsync(
                _currentUser.UserId, _currentUser.CompanyId, User.IsInRole("Owner"), request, ct);

            return Ok(user);
        }

        [HttpPut("me/password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
        {
            await _userUseCases.ChangePasswordAsync(_currentUser.UserId, _currentUser.SessionId, request, ct);

            return NoContent();
        }

        // ---------- Company Owner / Admin ----------

        // NUEVO: solo el Owner crea trabajadores, siempre en su empresa
        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
        {
            var user = await _userUseCases.CreateAsync(_currentUser.CompanyId, request, ct);

            return Ok(user);
        }

        [HttpPatch("{id:long}/role")]
        [Authorize(Roles = "Owner,PlatformAdmin")]
        public async Task<IActionResult> ChangeRole(long id, [FromBody] ChangeRoleRequest request, CancellationToken ct)
        {
            var user = await _userUseCases.ChangeRoleAsync(id, CompanyScope, request, ct);

            return Ok(user);
        }

        [HttpGet("my-company")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> GetMyCompanyUsers(CancellationToken ct)
        {
            var users = await _userUseCases.GetByCompanyAsync(_currentUser.CompanyId, ct);

            return Ok(users);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Owner,Admin,PlatformAdmin")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateUserRequest request, CancellationToken ct)
        {
            var user = await _userUseCases.UpdateAsync(id, CompanyScope, CanEditOwner, request, ct);

            return Ok(user);
        }

        [HttpPatch("{id:long}/deactivate")]
        [Authorize(Roles = "Owner,Admin,PlatformAdmin")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _userUseCases.DeactivateAsync(id, CompanyScope, CanEditOwner, _currentUser.UserId, ct);

            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        [Authorize(Roles = "Owner,Admin,PlatformAdmin")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _userUseCases.ActivateAsync(id, CompanyScope, CanEditOwner, ct);

            return NoContent();
        }

        // ---------- FazSeller staff only ----------

        [HttpGet]
        [Authorize(Roles = "PlatformAdmin")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var users = await _userUseCases.GetAllAsync(ct);

            return Ok(users);
        }

        // null = cualquier empresa (solo FazSeller)
        private long? CompanyScope =>
            User.IsInRole("PlatformAdmin") ? null : _currentUser.CompanyId;

        private bool CanEditOwner =>
            User.IsInRole("Owner") || User.IsInRole("PlatformAdmin");
    }
}