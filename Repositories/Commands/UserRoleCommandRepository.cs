using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class UserRoleCommandRepository : IUserRoleCommandRepository
    {
        private readonly AppDbContext _context;

        public UserRoleCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(UserRole entity)
        {
            _context.UserRoles.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(UserRole entity)
        {
            _context.UserRoles.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(UserRole entity)
        {
            _context.UserRoles.Remove(entity);
            return Task.CompletedTask;
        }

        public Task AssignRoleAsync(Guid userId, Guid roleId)
        {
            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RoleId = roleId,
                AssignedAt = DateTime.UtcNow
            };

            _context.UserRoles.Add(userRole);
            return Task.CompletedTask;
        }
    }
}