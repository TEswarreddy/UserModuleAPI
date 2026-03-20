using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IUserService
    {
        Task RegisterAsync(RegisterDto dto);
    }
}