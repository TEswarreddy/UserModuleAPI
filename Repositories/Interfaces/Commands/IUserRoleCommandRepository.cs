using UserModuleAPI.Models;
namespace UserModuleAPI.Repositories.Interfaces.Commands 
{
    public interface IUserRoleCommandRepository : ICommandRepository<UserRole>
    {
        Task AssignRoleAsync(Guid userId, Guid roleId);
    }
}