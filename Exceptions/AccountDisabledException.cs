using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class AccountDisabledException : AppException
    {
        public AccountDisabledException()
            : base("Account is disabled.", HttpStatusCode.Forbidden)
        {
        }
    }
}