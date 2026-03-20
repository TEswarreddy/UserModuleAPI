using Microsoft.EntityFrameworkCore;
using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Queries;
namespace UserModuleAPI.Repositories.Queries
{
    public class RolePermissionQueryRepository : IRolePermissionQueryRepository
    {
        private readonly AppDbContext _context;

        public RolePermissionQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RolePermission?> GetByIdAsync(Guid id)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(rp => rp.Id == id);
        }

        public async Task<List<RolePermission>> GetAllAsync()
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> RolePermissionExists(Guid roleId, Guid permissionId)
        {
            return await _context.RolePermissions
                .AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
        }

        public async Task<List<string>> GetPermissionsByUserIdAsync(Guid userId)
        {
            return await (
                from ur in _context.UserRoles
                join rp in _context.RolePermissions on ur.RoleId equals rp.RoleId
                join p in _context.Permissions on rp.PermissionId equals p.Id
                where ur.UserId == userId
                select p.Name
            ).Distinct().ToListAsync();
        }
    }
}