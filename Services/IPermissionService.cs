using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IPermissionService
    {
        Task CreatePermissionAsync(CreatePermissionDto dto);
    }
}