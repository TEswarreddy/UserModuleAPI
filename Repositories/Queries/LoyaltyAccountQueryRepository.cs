using Microsoft.EntityFrameworkCore;
using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Queries;
namespace UserModuleAPI.Repositories.Queries
{
    public class LoyaltyAccountQueryRepository : ILoyaltyAccountQueryRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyAccountQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyAccount?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<LoyaltyAccount>> GetAllAsync()
        {
            return await _context.LoyaltyAccounts
                .OrderByDescending(a => a.LastUpdated)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LoyaltyAccount?> GetLoyaltyAccountAsync(Guid userId)
        {
            return await _context.LoyaltyAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.UserId == userId);
        }
    }
}