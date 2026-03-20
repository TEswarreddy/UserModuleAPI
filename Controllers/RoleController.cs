using Microsoft.AspNetCore.Mvc;
using UserModuleAPI.DTOs;
using UserModuleAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [Authorize(Policy = "Role.Manage")]
        [HttpPost("create-role")]
        public async Task<IActionResult> CreateRole(RoleDto dto)
        {
            await _roleService.CreateRoleAsync(dto);
            return Ok("Role created successfully.");
        }

        [Authorize(Policy = "Role.Manage")]
        [HttpPost("update-role")]
        public async Task<IActionResult> UpdateRole(RoleDto dto)
        {
            await _roleService.UpdateRoleAsync(dto);
            return Ok("Role Updated successfully");
        }

        [Authorize(Policy = "Role.Manage")]
        [HttpPost("delete-role")]
        public async Task<IActionResult> DeleteRole(DeleteRoleDto dto)
        {
            await _roleService.DeleteRoleAsync(dto);
            return Ok("Role Deleted successfully");
        }

    }
}