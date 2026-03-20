using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class LoyaltyAccountCommandRepository : ILoyaltyAccountCommandRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyAccountCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(LoyaltyAccount entity)
        {
            _context.LoyaltyAccounts.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(LoyaltyAccount entity)
        {
            _context.LoyaltyAccounts.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(LoyaltyAccount entity)
        {
            _context.LoyaltyAccounts.Remove(entity);
            return Task.CompletedTask;
        }
    }
}