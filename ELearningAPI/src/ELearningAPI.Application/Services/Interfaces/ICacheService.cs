namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
        Task SetAsync<T>(string key, T value, IEnumerable<string> tags, CancellationToken cancellationToken = default);
        Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default);
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
        Task RemoveByTag(string tag, CancellationToken cancellationToken = default);
    }
}

