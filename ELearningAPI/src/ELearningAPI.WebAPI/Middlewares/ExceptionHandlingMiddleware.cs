using System.Net;
using System.Text.Json;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;

namespace ELearningAPI.WebAPI.Middlewares
{
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                await HandleExceptionAsync(context, e);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // BUILD RESPONSE OBJECT
            object responseObj = exception switch
            {
                ValidationException vex => CreateValidationResponse(vex),
                NotFoundException nfe => ApiResponse.ErrorResponse(
                    nfe.Message,
                    HttpStatusCode.NotFound
                ),
                BadRequestException bre => ApiResponse.ErrorResponse(
                    bre.Message,
                    HttpStatusCode.BadRequest
                ),
                UnauthorizedException ue => ApiResponse.ErrorResponse(
                    ue.Message,
                    HttpStatusCode.Unauthorized
                ),
                ForbiddenException fe => ApiResponse.ErrorResponse(
                    fe.Message,
                    HttpStatusCode.Forbidden
                ),
                CloudinaryException ce => ApiResponse.ErrorResponse(
                    ce.Message,
                    HttpStatusCode.InternalServerError
                ),
                _ => ApiResponse.ErrorResponse(
                    exception.Message,
                    HttpStatusCode.InternalServerError
                ),
            };

            int statusCode = exception is BaseException be
                ? be.StatusCode
                : (int)HttpStatusCode.InternalServerError;
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(responseObj, _jsonOptions);
        }

        private static ApiResponse CreateValidationResponse(ValidationException exception)
        {
            return ApiResponse.ValidationErrorResponse(
                exception.Errors,
                exception.Message,
                HttpStatusCode.BadRequest
            );
        }
    }
}
