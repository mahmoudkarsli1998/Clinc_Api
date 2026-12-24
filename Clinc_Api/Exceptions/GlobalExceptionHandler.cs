using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Clinc_Api.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ProblemDetailsFactory _problemDetailsFactory;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ProblemDetailsFactory problemDetailsFactory, ILogger<GlobalExceptionHandler> logger)
        {
            _problemDetailsFactory = problemDetailsFactory;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var statusCode = StatusCodes.Status500InternalServerError;
            var detail = "An unexpected error occurred. Please try again later.";

            if (exception is AppException appException)
            {
                statusCode = appException.StatusCode;
                detail = appException.Message;
            }
            else
            {
                // A real bug: log the full error, but never send its details to the client
                _logger.LogError(exception, "Unhandled exception on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            }

            var problemDetails = _problemDetailsFactory.CreateProblemDetails(
                httpContext,
                statusCode: statusCode,
                detail: detail,
                instance: httpContext.Request.Path);

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, options: null, contentType: "application/problem+json", ct);
            return true;
        }
    }
}
