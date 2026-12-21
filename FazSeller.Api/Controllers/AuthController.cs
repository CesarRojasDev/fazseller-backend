using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthUseCases _authUseCases;
        private readonly ICurrentUserService _currentUser;

        public AuthController(IAuthUseCases authUseCases, ICurrentUserService currentUser)
        {
            _authUseCases = authUseCases;
            _currentUser = currentUser;
        }

        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            var result = await _authUseCases.GetMeAsync(_currentUser.UserId, ct);
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            var result = await _authUseCases.RegisterAsync(request, ct);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var result = await _authUseCases.LoginAsync(request, ct);
            return Ok(result);
        }
    }
}