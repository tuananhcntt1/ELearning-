using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API HTTP 401 bad request error.
    /// </summary>
    public class ApiUnauthorizedException : ApiHttpException
    {
        public ApiUnauthorizedException(
            string message = "Unauthorized.",
            Dictionary<string, List<string>>? errors = null
        )
            : base(message, HttpStatusCode.Unauthorized, errors) { }
    }
}
