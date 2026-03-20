using Microsoft.EntityFrameworkCore;
using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Queries;
namespace UserModuleAPI.Repositories.Queries
{
    public class UserRoleQueryRepository : IUserRoleQueryRepository
    {
        private readonly AppDbContext _context;

        public UserRoleQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserRole?> GetByIdAsync(Guid id)
        {
            return await _context.UserRoles
                .AsNoTracking()
                .FirstOrDefaultAsync(ur => ur.Id == id);
        }

        public async Task<List<UserRole>> GetAllAsync()
        {
            return await _context.UserRoles
                .OrderByDescending(ur => ur.AssignedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<string>> GetUserRolesAsync(Guid userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Join(_context.Roles,
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => r.Name)
                .ToListAsync();
        }

        public async Task<bool> UserRoleExists(Guid userId, Guid roleId)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        }
    }
}