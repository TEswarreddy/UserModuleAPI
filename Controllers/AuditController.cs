using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserModuleAPI.Services;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Controllers
{
    [ApiController]
    [Route("api/audit")]
    [Authorize(Policy = "Audit.View")]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        // Get My Logs
        [HttpGet("my-logs")]
        public async Task<IActionResult> GetMyLogs(
            int page = 1,
            int pageSize = 10)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            

            if (userIdClaim == null)
                throw new UnauthorizedException("User identifier claim is missing.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid user identifier format.");


            var logs = await _auditService.GetUserAuditLogsAsync(userId);

            return Ok(logs);
        }

        // Get Logs By Entity
        
        [HttpGet("entity")]
        public async Task<IActionResult> GetEntityLogs(string entityName,Guid entityId)
        {
            var logs = await _auditService.GetEntityAuditLogsAsync(entityName, entityId);

            return Ok(logs);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _auditService.GetAllLogsAsync();

            return Ok(logs);
        }
    }
}