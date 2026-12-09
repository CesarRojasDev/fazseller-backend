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

        public UserController(IUserUseCases userUseCases)
        {
            _userUseCases = userUseCases;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var users = await _userUseCases.GetAllAsync(ct);
            return Ok(users);
        }
    }
}