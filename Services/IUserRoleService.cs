using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IUserRoleService
    {
        Task AssignRoleToUserAsync(AssignRoleDto dto);
    }
}