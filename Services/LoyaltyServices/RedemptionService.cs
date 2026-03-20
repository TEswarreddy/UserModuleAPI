using UserModuleAPI.Models;
using UserModuleAPI.Exceptions;
namespace UserModuleAPI.Services.LoyaltyServices
{
    public class RedemptionService : IRedemptionService
    {
        public void Redeem(LoyaltyAccount account, int points)
        {
            if (points <= 0)
                throw new InvalidRedemptionException("Invalid redemption amount.");

            if (account.PointsBalance < points)
                throw new InsufficientPointsException("Insufficient points.");

            account.PointsBalance -= points;
        }

        public void Reverse(LoyaltyAccount account, int deductedPoints, decimal ticketPrice)
        {
            account.PointsBalance = Math.Max(0, account.PointsBalance - deductedPoints);
            account.TotalSpentAmount = Math.Max(0, account.TotalSpentAmount - ticketPrice);
            account.TotalFlights = Math.Max(0, account.TotalFlights - 1);
        }
    }
}