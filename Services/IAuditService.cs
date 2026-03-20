using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IAuditService
    {
        Task LogAsync(CreateAuditLogDto dto);

        Task<List<AuditLogResponseDto>> GetUserAuditLogsAsync(Guid userId);
        Task<List<AuditLogResponseDto>> GetEntityAuditLogsAsync(string entityName, Guid entityId);
        Task<List<AuditLogResponseDto>> GetAllLogsAsync();
    }
}
