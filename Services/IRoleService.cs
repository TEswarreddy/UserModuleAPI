using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IRoleService
    {
        Task CreateRoleAsync(RoleDto dto);
        Task UpdateRoleAsync(RoleDto roleDto);
        Task DeleteRoleAsync(DeleteRoleDto roleDto);
    }
}