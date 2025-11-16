using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API HTTP 400 bad request error.
    /// </summary>
    public class ApiBadRequestException : ApiHttpException
    {
        public ApiBadRequestException(string message = "Bad request.", Dictionary<string, List<string>>? errors = null)
            : base(message, HttpStatusCode.BadRequest, errors) { }
    }
}
