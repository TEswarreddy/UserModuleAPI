using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IPermissionQueryRepository : IQueryRepository<Permission>
    {
        Task<Permission?> GetByNameAsync(string name);
    }
}