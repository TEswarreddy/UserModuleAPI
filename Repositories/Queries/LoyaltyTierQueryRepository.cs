using Microsoft.EntityFrameworkCore;
using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Queries;
namespace UserModuleAPI.Repositories.Queries
{
    public class LoyaltyTierQueryRepository : ILoyaltyTierQueryRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyTierQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyTier?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyTiers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<LoyaltyTier>> GetAllAsync()
        {
            return await _context.LoyaltyTiers
                .OrderByDescending(t => t.Name)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LoyaltyTier?> GetByNameAsync(string name)
        {
            return await _context.LoyaltyTiers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Name == name);
        }
    }
}