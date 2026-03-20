using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class PermissionAlreadyExistsException : AppException
    {
        public PermissionAlreadyExistsException(string name)
            : base($"Permission '{name}' already exists.", HttpStatusCode.Conflict)
        {
        }
    }
}