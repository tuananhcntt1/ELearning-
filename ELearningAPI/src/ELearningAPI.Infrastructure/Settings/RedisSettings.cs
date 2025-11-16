namespace ELearningAPI.Infrastructure.Settings
{
    public class RedisSettings
    {
        public required string DefaultConnection { get; set; }
        public required string User { get; set; }
        public required string Password { get; set; }
        public int ConnectTimeout { get; set; }
        public int ConnectRetry { get; set; }
        public bool AbortOnConnectFail { get; set; }
    }
}
