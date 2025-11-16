using System.Net;

namespace WebApp.DTOs
{
    /// <summary>
    /// Represents API response body with result data.
    /// </summary>
    /// <typeparam name="TData">Type of data in response</typeparam>
    public class ApiResponseBodyWithData<TData> : ApiResponseBody
    {
        public TData? Data { get; set; }
    }
}
