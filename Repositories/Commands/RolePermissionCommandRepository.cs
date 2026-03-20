using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class RolePermissionCommandRepository : IRolePermissionCommandRepository
    {
        private readonly AppDbContext _context;

        public RolePermissionCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(RolePermission entity)
        {
            _context.RolePermissions.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(RolePermission entity)
        {
            _context.RolePermissions.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(RolePermission entity)
        {
            _context.RolePermissions.Remove(entity);
            return Task.CompletedTask;
        }
    }
}