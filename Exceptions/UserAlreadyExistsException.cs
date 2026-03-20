using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class UserAlreadyExistsException : AppException
    {
        public UserAlreadyExistsException(string email)
            : base($"User with email '{email}' already exists.", HttpStatusCode.Conflict)
        {
        }
    }
}