using System.Net;
using System.Text.Json;
namespace UserModuleAPI.Exceptions
{
    public class InsufficientPointsException : AppException
    {
        public InsufficientPointsException(string message)
            : base(message, HttpStatusCode.BadRequest) { }
    }
}