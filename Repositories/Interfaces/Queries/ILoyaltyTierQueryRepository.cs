using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public interface ILoyaltyTierQueryRepository : IQueryRepository<LoyaltyTier>
    {
        Task<LoyaltyTier?> GetByNameAsync(string name);
    }
}