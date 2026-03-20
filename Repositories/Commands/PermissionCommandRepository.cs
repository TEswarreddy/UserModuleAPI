using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class PermissionCommandRepository : IPermissionCommandRepository
    {
        private readonly AppDbContext _context;

        public PermissionCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Permission entity)
        {
            _context.Permissions.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Permission entity)
        {
            _context.Permissions.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Permission entity)
        {
            _context.Permissions.Remove(entity);
            return Task.CompletedTask;
        }
    }
}