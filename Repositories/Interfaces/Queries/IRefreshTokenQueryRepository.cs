using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface IRefreshTokenQueryRepository : IQueryRepository<RefreshToken>
    {
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
    }
}