using System.Net;
using System.Text.Json;

namespace ABCPharmacy.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Move request to next middleware
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log error
                _logger.LogError(ex,
                    "An unhandled exception occurred.");

                // Response settings
                context.Response.ContentType =
                    "application/json";

                context.Response.StatusCode =
                    ex switch
                    {
                        KeyNotFoundException =>
                            (int)HttpStatusCode.NotFound,

                        InvalidOperationException =>
                            (int)HttpStatusCode.BadRequest,

                        _ =>
                            (int)HttpStatusCode.InternalServerError
                    };

                // Custom error response
                var response = new
                {
                    message = ex.Message
                };

                var jsonResponse =
                    JsonSerializer.Serialize(response);

                await context.Response
                    .WriteAsync(jsonResponse);
            }
        }
    }
}