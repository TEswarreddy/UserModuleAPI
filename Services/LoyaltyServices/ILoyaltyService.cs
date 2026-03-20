using UserModuleAPI.Models;

namespace UserModuleAPI.Services.LoyaltyServices
{
    public interface ILoyaltyService
    {
        Task AddFlightPointsAsync(Guid userId, decimal ticketPrice);
    }
}