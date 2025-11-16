namespace ELearningAPI.Application.Common
{
    public class RequestLogModel
    {
        public string RequestId { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string QueryString { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public string RemoteIpAddress { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime RequestTime { get; set; }
        public long ResponseTimeMs { get; set; }
        public int StatusCode { get; set; }
        public long? RequestSize { get; set; }
        public long? ResponseSize { get; set; }
        public string? RequestBody { get; set; }
        public string? ResponseBody { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
    }
}
