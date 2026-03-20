using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(User user);
        Task<AuthResponseDto> RefreshAsync(string token);
    }
}