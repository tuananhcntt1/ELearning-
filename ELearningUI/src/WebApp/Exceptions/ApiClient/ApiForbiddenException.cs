using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API HTTP 403 forbidden error.
    /// </summary>
    public class ApiForbiddenException : ApiHttpException
    {
        public ApiForbiddenException(string message = "Forbidden.", Dictionary<string, List<string>>? errors = null)
            : base(message, HttpStatusCode.Forbidden, errors) { }
    }
}
