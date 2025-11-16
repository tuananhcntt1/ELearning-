using System.Net;

namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// API HTTP 404 not found error.
    /// </summary>
    public class ApiNotFoundException : ApiHttpException
    {
        public ApiNotFoundException(string message = "Item not found.", Dictionary<string, List<string>>? errors = null)
            : base(message, HttpStatusCode.NotFound, errors) { }
    }
}
