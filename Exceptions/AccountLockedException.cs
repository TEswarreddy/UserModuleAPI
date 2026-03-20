using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class AccountLockedException : AppException
    {
        public AccountLockedException()
            : base("Account is temporarily locked.", HttpStatusCode.Forbidden)
        {
        }
    }
}