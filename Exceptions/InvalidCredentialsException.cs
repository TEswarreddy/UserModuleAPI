using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class InvalidCredentialsException : AppException
    {
        public InvalidCredentialsException()
            : base("Invalid email or password.", HttpStatusCode.Unauthorized)
        {
        }
    }
}