using System.Net;
using System.Text.Json;
namespace UserModuleAPI.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message)
            : base(message, HttpStatusCode.Unauthorized) { }
    }
}