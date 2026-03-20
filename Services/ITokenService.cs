using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface ITokenService
    {
        Task<AuthResponseDto> GenerateTokensAsync(User user);
    }
}