using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class InvalidRefreshTokenException : AppException
    {
        public InvalidRefreshTokenException(string message)
            : base(message, HttpStatusCode.Unauthorized)
        {
        }
    }
}