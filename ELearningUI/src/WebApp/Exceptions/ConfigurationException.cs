namespace WebApp.Exceptions
{
    /// <summary>
    /// Configuration error.
    /// </summary>
    public class ConfigurationException : ApplicationException
    {
        public ConfigurationException(string message)
            : base(message) { }
    }
}
