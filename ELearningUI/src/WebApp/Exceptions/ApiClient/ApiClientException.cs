namespace WebApp.Exceptions.ApiClient
{
    /// <summary>
    /// Unexpected API client error.
    /// </summary>
    public class ApiClientException : ApplicationException
    {
        public ApiClientException(string message)
            : base(message) { }
    }
}
