using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IUserQueryRepository : IQueryRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithProfileAsync(Guid userId);
    }
}