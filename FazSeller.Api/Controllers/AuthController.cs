using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthUseCases _authUseCases;
        private readonly ICurrentUserService _currentUser;

        public AuthController(IAuthUseCases authUseCases, ICurrentUserService currentUser)
        {
            _authUseCases = authUseCases;
            _currentUser = currentUser;
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            var result = await _authUseCases.GetMeAsync(_currentUser.UserId, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            var result = await _authUseCases.RegisterAsync(request, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var result = await _authUseCases.LoginAsync(request, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
        {
            var result = await _authUseCases.RefreshAsync(request, ct);
            return Ok(result);
        }

        // Anónimo para poder cerrar sesión aunque el JWT ya haya vencido
        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request, CancellationToken ct)
        {
            await _authUseCases.LogoutAsync(request, ct);
            return NoContent();
        }
    }
}