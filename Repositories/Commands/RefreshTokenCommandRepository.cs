using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class RefreshTokenCommandRepository : IRefreshTokenCommandRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(RefreshToken entity)
        {
            _context.RefreshTokens.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(RefreshToken entity)
        {
            _context.RefreshTokens.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(RefreshToken entity)
        {
            _context.RefreshTokens.Remove(entity);
            return Task.CompletedTask;
        }
    }
}