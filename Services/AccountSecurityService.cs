using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Services
{
    public class AccountSecurityService : IAccountSecurityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AccountSecurityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void ValidateAccountStatus(User user)
        {
            if (!user.IsActive)
                throw new AccountDisabledException();

            if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
                throw new AccountLockedException();
        }

        public async Task HandleFailedLoginAsync(User user)
        {
            user.FailedLoginAttempts++;

            if (user.FailedLoginAttempts >= 5)
            {
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                user.FailedLoginAttempts = 0;
            }

            await _unitOfWork.UserCommands.UpdateAsync(user);
            await _unitOfWork.CommitAsync();
        }

        public async Task HandleSuccessfulLoginAsync(User user)
        {
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            user.LastLoginAt = DateTime.UtcNow;

            await _unitOfWork.UserCommands.UpdateAsync(user);
            await _unitOfWork.CommitAsync();
        }
    }
}