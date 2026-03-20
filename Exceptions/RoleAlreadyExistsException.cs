using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class RoleAlreadyExistsException : AppException
    {
        public RoleAlreadyExistsException(string name)
            : base($"Role '{name}' already exists.", HttpStatusCode.Conflict)
        {
        }
    }
}