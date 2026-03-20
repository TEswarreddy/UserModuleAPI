using UserModuleAPI.Models;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public interface ILoyaltyAccountService
    {
        Task<LoyaltyAccount> GetOrCreateAsync(Guid userId);

    }
}