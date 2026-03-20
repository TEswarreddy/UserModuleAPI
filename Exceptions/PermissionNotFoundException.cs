using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class PermissionNotFoundException : AppException
    {
        public PermissionNotFoundException()
            : base("Permission not found.", HttpStatusCode.NotFound)
        {
        }
    }
}