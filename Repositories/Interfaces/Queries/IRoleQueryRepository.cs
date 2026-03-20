using UserModuleAPI.Models;

namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IRoleQueryRepository : IQueryRepository<Role>
    {
        Task<Role?> GetRoleByNameAsync(string roleName);
    }
}