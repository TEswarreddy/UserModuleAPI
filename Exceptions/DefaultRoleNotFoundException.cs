using System.Net;

namespace UserModuleAPI.Exceptions
{
    public class DefaultRoleNotFoundException : AppException
    {
        public DefaultRoleNotFoundException()
            : base("Default role not found.", HttpStatusCode.InternalServerError)
        {
        }
    }
}