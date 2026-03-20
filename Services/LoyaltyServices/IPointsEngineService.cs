namespace UserModuleAPI.Services.LoyaltyServices
{
    public interface IPointsEngineService
    {
        Task<int> CalculatePoints(decimal ticketPrice, string tierName);
    }
}