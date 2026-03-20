using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{

    public interface IAuditLogQueryRepository : IQueryRepository<AuditLog>
    {
        Task<List<AuditLog>> GetUserLogsAsync(Guid userId);
        Task<List<AuditLog>> GetEntityLogsAsync(string entityName, Guid entityId);
    }
}