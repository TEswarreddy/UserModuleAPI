using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IRolePermissionService
    {
        Task AssignPermissionToRoleAsync(AssignPermissionDto dto);
    }
}