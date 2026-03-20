using UserModuleAPI.Models;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
namespace UserModuleAPI.Repositories.Commands
{
    public class AuditLogCommandRepository : IAuditLogCommandRepository
    {
        private readonly AppDbContext _context;

        public AuditLogCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(AuditLog entity)
        {
            _context.AuditLogs.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(AuditLog entity)
        {
            _context.AuditLogs.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(AuditLog entity)
        {
            _context.AuditLogs.Remove(entity);
            return Task.CompletedTask;
        }
    }
}