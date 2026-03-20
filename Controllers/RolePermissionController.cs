using Microsoft.AspNetCore.Mvc;
using UserModuleAPI.DTOs;
using UserModuleAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolePermissionController : ControllerBase
    {
        private readonly IRolePermissionService _rolePermissionService;

        public RolePermissionController(IRolePermissionService rolePermissionService)
        {
            _rolePermissionService = rolePermissionService;
        }

        [Authorize(Policy="Permission.Manage")]
        [HttpPost("assign-permission")]
        public async Task<IActionResult> AssignPermission(AssignPermissionDto dto)
        {
            await _rolePermissionService.AssignPermissionToRoleAsync(dto);
            return Ok("Permission assigned successfully.");
        }
    }
}