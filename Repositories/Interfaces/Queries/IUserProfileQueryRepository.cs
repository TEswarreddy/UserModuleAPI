using UserModuleAPI.Models;

namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IUserProfileQueryRepository : IQueryRepository<UserProfile>
    {
        Task<UserProfile?> GetUserProfileAsync(Guid userId);
    }
}