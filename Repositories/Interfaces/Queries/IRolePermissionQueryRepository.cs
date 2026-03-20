using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IRolePermissionQueryRepository : IQueryRepository<RolePermission>
    {
        Task<bool> RolePermissionExists(Guid roleId, Guid permissionId);
        Task<List<string>> GetPermissionsByUserIdAsync(Guid userId);
    }
}