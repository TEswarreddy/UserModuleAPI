using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public class LoyaltyAccountService : ILoyaltyAccountService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoyaltyAccountService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LoyaltyAccount> GetOrCreateAsync(Guid userId)
        {
            // Query repository (Read side)
            var account = await _unitOfWork
                .LoyaltyAccountQueries
                .GetLoyaltyAccountAsync(userId);

            if (account != null)
                return account;

            var newAccount = new LoyaltyAccount
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                LoyaltyNumber = GenerateNumber(),
                PointsBalance = 0,
                TierLevel = "Silver",
                TotalSpentAmount = 0,
                TotalFlights = 0,
                LastUpdated = DateTime.UtcNow
            };

            //  Command repository
            await _unitOfWork.LoyaltyAccountCommands.AddAsync(newAccount);

            // Commit transaction
            await _unitOfWork.CommitAsync();

            return newAccount;
        }

        private string GenerateNumber()
        {
            return "AIR" + DateTime.UtcNow.Ticks.ToString()[^8..];
        }
    }
}