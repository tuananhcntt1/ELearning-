using ELearningAPI.Application.Services.Interfaces;
using Microsoft.Extensions.Logging;
using ZiggyCreatures.Caching.Fusion;

namespace ELearningAPI.Infrastructure.Services
{
    /// <summary>
    /// Implementation of ICacheService using FusionCache for distributed caching operations.
    /// Provides caching functionality with support for tags, expiration, and distributed cache invalidation.
    /// </summary>
    public class FusionCacheService : ICacheService
    {
        private readonly IFusionCache _fusionCache;
        private readonly ILogger<FusionCacheService> _logger;

        /// <summary>
        /// Initializes a new instance of the FusionCacheService class.
        /// </summary>
        /// <param name="fusionCache">The FusionCache instance for cache operations.</param>
        /// <param name="logger">The logger instance for logging cache operations.</param>
        public FusionCacheService(IFusionCache fusionCache, ILogger<FusionCacheService> logger)
        {
            _fusionCache = fusionCache ?? throw new ArgumentNullException(nameof(fusionCache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves a cached value by key.
        /// </summary>
        /// <typeparam name="T">The type of the cached value.</typeparam>
        /// <param name="key">The cache key to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>The cached value if found; otherwise, the default value for type T.</returns>
        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Attempting to retrieve cache entry with key: {CacheKey}", key);

                var result = await _fusionCache.GetOrDefaultAsync<T>(key, token: cancellationToken);

                _logger.LogDebug(result != null ? "Cache hit for key: {CacheKey}" : "Cache miss for key: {CacheKey}", key);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cache entry with key: {CacheKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Sets a value in the cache with the specified key and tags.
        /// </summary>
        /// <typeparam name="T">The type of the value to cache.</typeparam>
        /// <param name="key">The cache key to set.</param>
        /// <param name="value">The value to cache.</param>
        /// <param name="tags">Tags associated with the cache entry for grouped invalidation.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task SetAsync<T>(string key, T value, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Setting cache entry with key: {CacheKey}, tags: {Tags}", key, tags);

                await _fusionCache.SetAsync<T>(
                    key,
                    value,
                    tags: tags,
                    token: cancellationToken
                );

                _logger.LogDebug("Successfully set cache entry with key: {CacheKey}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache entry with key: {CacheKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Gets a cached value or sets it using the provided factory function if not found (cache-aside pattern).
        /// </summary>
        /// <typeparam name="T">The type of the value to cache.</typeparam>
        /// <param name="key">The cache key to get or set.</param>
        /// <param name="factory">A factory function that generates the value if the key is not found in cache.</param>
        /// <param name="tags">Tags associated with the cache entry for grouped invalidation.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation that returns the cached or newly generated value.</returns>
        /// <remarks>
        /// The factory function receives a CancellationToken parameter and should return a Task&lt;T&gt;.
        /// Cache options (expiration, priority, etc.) are configured globally in the application startup.
        /// </remarks>
        public async Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Executing GetOrSet for cache key: {CacheKey}, tags: {Tags}", key, tags);
                var result = await _fusionCache.GetOrSetAsync<T>(
                    key,
                    factory,
                    tags: tags,
                    token: cancellationToken
                );
                _logger.LogDebug("Successfully executed GetOrSet for cache key: {CacheKey}", key);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing GetOrSet for cache key: {CacheKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Removes a cached entry by key.
        /// </summary>
        /// <param name="key">The cache key to remove.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Removing cache entry with key: {CacheKey}", key);

                await _fusionCache.RemoveAsync(key, token: cancellationToken);

                _logger.LogDebug("Successfully removed cache entry with key: {CacheKey}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache entry with key: {CacheKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Removes all cached entries associated with the specified tag.
        /// </summary>
        /// <param name="tag">The tag used to identify cache entries to remove.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveByTag(string tag, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("Removing cache entries with tag: {Tag}", tag);

                await _fusionCache.RemoveByTagAsync(tag, token: cancellationToken);

                _logger.LogInformation("Successfully removed cache entries with tag: {Tag}", tag);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache entries with tag: {Tag}", tag);
                throw;
            }
        }
    }
}