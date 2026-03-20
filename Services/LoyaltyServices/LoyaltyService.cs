using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public class LoyaltyService : ILoyaltyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoyaltyAccountService _loyaltyAccountService;
        private readonly IPointsEngineService _pointsEngineService;
        private readonly ITierService _tierService;

        public LoyaltyService(
            IUnitOfWork unitOfWork,
            IPointsEngineService pointEngineService,
            ILoyaltyAccountService loyaltyAccountService,
            ITierService tierService)
        {
            _unitOfWork = unitOfWork;
            _pointsEngineService = pointEngineService;
            _loyaltyAccountService = loyaltyAccountService;
            _tierService = tierService;
        }

        public async Task AddFlightPointsAsync(Guid userId, decimal ticketPrice)
        {
            // Get or create account
            var account = await _loyaltyAccountService.GetOrCreateAsync(userId);

            // Calculate earned points
            var earnedPoints = await _pointsEngineService
                .CalculatePoints(ticketPrice, account.TierLevel);

            // Update values
            account.PointsBalance += earnedPoints;
            account.TotalSpentAmount += ticketPrice;
            account.TotalFlights += 1;

            account.TierLevel =await _tierService
                .DetermineTier(account.TotalSpentAmount, account.TotalFlights);

            account.LastUpdated = DateTime.UtcNow;

            // Use Command Repository
            await _unitOfWork
                .LoyaltyAccountCommands
                .UpdateAsync(account);

            // Commit transaction
            await _unitOfWork.CommitAsync();
        }
    }
}