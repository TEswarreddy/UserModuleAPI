using Microsoft.AspNetCore.Mvc;
using UserModuleAPI.DTOs;
using UserModuleAPI.Services;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            AuthResponseDto responseDto = await _authService.LoginAsync(dto);

            return Ok(responseDto);
        }
    }
}