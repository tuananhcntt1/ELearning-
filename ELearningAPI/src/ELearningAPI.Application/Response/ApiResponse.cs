using System.Net;

namespace ELearningAPI.Application.Response
{
    public class ApiResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public HttpStatusCode StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public Dictionary<string, string[]>? Errors { get; set; }

        public static ApiResponse SuccessResponse(
            string message = "Request Success",
            HttpStatusCode statusCode = HttpStatusCode.OK
        ) =>
            new()
            {
                IsSuccess = true,
                Message = message,
                StatusCode = statusCode,
            };

        public static ApiResponse ErrorResponse(
            string message = "Request Failed",
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError
        ) =>
            new()
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode,
            };

        public static ApiResponse ValidationErrorResponse(
            Dictionary<string, string[]> errors,
            string message = "One or more validation errors occurred.",
            HttpStatusCode statusCode = HttpStatusCode.BadRequest
        ) =>
            new()
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode,
                Errors = errors,
            };
    }

    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }

        public static ApiResponse<T> SuccessResponse(
            T data,
            string message = "Request Success",
            HttpStatusCode statusCode = HttpStatusCode.OK
        ) =>
            new()
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                StatusCode = statusCode,
            };

        public static new ApiResponse<T> ErrorResponse(
            string message = "Request Failed",
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError
        ) =>
            new()
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode,
            };
    }
}
