using UserModuleAPI.Repositories.Interfaces.Queries;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public class PointsEngineService : IPointsEngineService
    {
        private readonly ILoyaltyTierQueryRepository _loyaltyTierQueryRepository;

        public PointsEngineService(ILoyaltyTierQueryRepository loyaltyTierQueryRepository)
        {
            _loyaltyTierQueryRepository = loyaltyTierQueryRepository;
        }

        public async Task<int> CalculatePoints(decimal ticketPrice, string tierName)
        {
            var basePoints = (int)(ticketPrice / 100);

            var tier = await _loyaltyTierQueryRepository.GetByNameAsync(tierName);

            var multiplier = tier?.Multiplier ?? 1m;

            return (int)(basePoints * multiplier);
        }
    }
}