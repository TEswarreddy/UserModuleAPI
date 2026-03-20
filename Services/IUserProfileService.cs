using UserModuleAPI.DTOs;
namespace UserModuleAPI.Services
{
    public interface IUserProfileService
    {
        Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    }
}