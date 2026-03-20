using Microsoft.AspNetCore.Mvc;
using UserModuleAPI.DTOs;
using UserModuleAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRoleController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        [Authorize(Policy = "Role.Manage")]
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(AssignRoleDto dto)
        {
            await _userRoleService.AssignRoleToUserAsync(dto);
            return Ok("Role assigned successfully.");
        }

    }
}