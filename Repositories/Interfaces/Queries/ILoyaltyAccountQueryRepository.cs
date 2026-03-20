using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface ILoyaltyAccountQueryRepository : IQueryRepository<LoyaltyAccount>
    {
        Task<LoyaltyAccount?> GetLoyaltyAccountAsync(Guid userId);
    }
}