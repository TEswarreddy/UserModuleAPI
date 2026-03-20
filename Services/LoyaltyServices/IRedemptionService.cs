using UserModuleAPI.Models;
namespace UserModuleAPI.Services.LoyaltyServices
{
    public interface IRedemptionService
    {
        void Redeem(LoyaltyAccount account, int points);
        void Reverse(LoyaltyAccount account, int deductedPoints, decimal ticketPrice);
    }
}