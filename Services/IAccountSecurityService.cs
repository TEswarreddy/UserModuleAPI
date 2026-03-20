using UserModuleAPI.Models;
namespace UserModuleAPI.Services
{
    public interface IAccountSecurityService
    {
        public void ValidateAccountStatus(User user);
        Task HandleFailedLoginAsync(User user);
        Task HandleSuccessfulLoginAsync(User user);
    }
}