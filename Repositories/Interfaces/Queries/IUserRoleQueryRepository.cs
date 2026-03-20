using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IUserRoleQueryRepository : IQueryRepository<UserRole>
    {
        Task<List<string>> GetUserRolesAsync(Guid userId);
        Task<bool> UserRoleExists(Guid userId, Guid roleId);
    }
}