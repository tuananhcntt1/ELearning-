using System.Net;

namespace WebApp.DTOs
{
    /// <summary>
    /// Represents API response body with no result data.
    /// </summary>
    public class ApiResponseBody
    {
        public bool IsSuccess { get; set; }

        public required string Message { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public Dictionary<string, List<string>>? Errors { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
