using Microsoft.AspNetCore.Mvc;
using UserModuleAPI.DTOs;
using UserModuleAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [Authorize(Policy="Permission.Manage")]
        [HttpPost("create-permission")]
        public async Task<IActionResult> CreatePermission(CreatePermissionDto dto)
        {
            await _permissionService.CreatePermissionAsync(dto);
            return Ok("Permission created successfully.");
        }
    }
}