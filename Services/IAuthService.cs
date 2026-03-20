using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}