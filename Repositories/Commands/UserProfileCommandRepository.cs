using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class UserProfileCommandRepository : IUserProfileCommandRepository
    {
        private readonly AppDbContext _context;

        public UserProfileCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(UserProfile entity)
        {
            _context.UserProfiles.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(UserProfile entity)
        {
            _context.UserProfiles.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(UserProfile entity)
        {
            _context.UserProfiles.Remove(entity);
            return Task.CompletedTask;
        }
    }
}