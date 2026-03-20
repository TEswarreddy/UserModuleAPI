using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class RoleNotFoundException : AppException
    {
        public RoleNotFoundException()
            : base("Role not found.", HttpStatusCode.NotFound)
        {
        }
    }
}