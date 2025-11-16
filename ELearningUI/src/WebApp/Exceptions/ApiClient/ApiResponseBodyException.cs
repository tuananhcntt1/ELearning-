using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API response body error.
    /// </summary>
    public class ApiResponseBodyException : ApiClientException
    {
        public ApiResponseBodyException(string message)
            : base($"Response body has problems. {message}") { }
    }
}
