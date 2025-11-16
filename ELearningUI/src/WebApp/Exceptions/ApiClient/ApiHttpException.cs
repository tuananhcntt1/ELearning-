using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API HTTP error.
    /// </summary>
    public class ApiHttpException : ApiClientException
    {
        public HttpStatusCode StatusCode { get; }

        public Dictionary<string, List<string>> Errors { get; }

        public ApiHttpException(
            string message,
            HttpStatusCode statusCode,
            Dictionary<string, List<string>>? errors = null
        )
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? [];
        }
    }
}
