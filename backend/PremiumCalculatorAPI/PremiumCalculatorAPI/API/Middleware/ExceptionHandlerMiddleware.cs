using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using PremiumCalculatorAPI.Application.DTOs;
using PremiumCalculatorAPI.Domain.Exceptions;

namespace PremiumCalculatorAPI.API.Middleware
{
    public class ExceptionHandlerMiddleware : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception has occurred");

            var response = httpContext.Response;
            response.ContentType = "application/json";

            var errorResponse = new ErrorResponseDto
            {
                TraceId = httpContext.TraceIdentifier
            };

            switch (exception)
            {
                case PremiumCalculatorException pcEx:
                    response.StatusCode = (int)pcEx.StatusCode;
                    errorResponse.Message = pcEx.Message;
                    errorResponse.StatusCode = (int)pcEx.StatusCode;
                    break;

                case ArgumentException argEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = "Invalid input parameter";
                    errorResponse.Detail = argEx.Message;
                    errorResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse.Message = "An unexpected error occurred";
                    errorResponse.Detail = "Please contact support if the problem persists";
                    errorResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            await response.WriteAsJsonAsync(errorResponse, cancellationToken);
            return true;
        }
    }
}