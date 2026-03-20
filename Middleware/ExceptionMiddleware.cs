using System.Net;
using System.Text.Json;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing request.");

            context.Response.ContentType = "application/json";

            int statusCode;
            string message;

            if (ex is AppException appEx)
            {
                statusCode = (int)appEx.StatusCode;
                message = appEx.Message; 
            }
            else
            {
                statusCode = (int)HttpStatusCode.InternalServerError;
                message = "An unexpected error occurred. Please contact support.";
            }

            context.Response.StatusCode = statusCode;

            var response = new
            {
                success = false,
                statusCode,
                message
            };

            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);
        }
    }
}