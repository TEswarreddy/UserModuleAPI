using UserModuleAPI.Repositories.Interfaces.Queries;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public class TierService : ITierService
    {
        private readonly ILoyaltyTierQueryRepository _tierQueryRepository;

        public TierService(ILoyaltyTierQueryRepository tierQueryRepository)
        {
            _tierQueryRepository = tierQueryRepository;
        }

        public async Task<string> DetermineTier(decimal totalSpent, int totalFlights)
        {
            // Fetch all tiers 
            var tiers = await _tierQueryRepository.GetAllAsync();

            var eligibleTier = tiers
                .Where(t => totalSpent >= t.MinSpent || totalFlights >= t.MinFlights)
                .OrderByDescending(t => t.MinSpent)
                .FirstOrDefault();

            return eligibleTier?.Name ?? "Silver";
        }
    }
}