namespace ELearningAPI.Infrastructure.Settings
{
    public class FusionCacheSettings
    {
        public int DurationSeconds { get; set; }
        public bool IsFailSafeEnabled { get; set; }
        public int FailSafeThrottleSeconds { get; set; }
        public int FailSafeMaxDuration { get; set; }
        public int DistributedCacheHardTimeout { get; set; }
    }
}
