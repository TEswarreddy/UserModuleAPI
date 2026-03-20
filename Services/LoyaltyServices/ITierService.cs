namespace UserModuleAPI.Services.LoyaltyServices
{
    public interface ITierService
    {
        Task<string> DetermineTier(decimal totalSpent, int totalFlights);
        
    }
}