using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace ChatDemo.Server.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IDistributedCache distributedCache, ILogger<RedisCacheService> logger)
        {
            _distributedCache = distributedCache;
            _logger = logger;
        }

        public T? Get<T>(string key)
        {
            var value = _distributedCache.GetString(key);

            if (value != null)
            {
                _logger.LogDebug("Cache hit for key: {Key}", key);
                return JsonSerializer.Deserialize<T>(value);
            }

            _logger.LogDebug("Cache miss for key: {Key}", key);
            return default;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var value = await _distributedCache.GetStringAsync(key);

            if (value != null)
            {
                _logger.LogDebug("Cache hit for key: {Key}", key);
                return JsonSerializer.Deserialize<T>(value);
            }

            _logger.LogDebug("Cache miss for key: {Key}", key);
            return default;
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions();

            if (expiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = expiration.Value;
            }
            else
            {
                options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            }

            var jsonValue = JsonSerializer.Serialize(value);
            _distributedCache.SetString(key, jsonValue, options);
            _logger.LogDebug("Cache set for key: {Key}, expiration: {Expiration}", key, expiration ?? TimeSpan.FromMinutes(30));
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions();

            if (expiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = expiration.Value;
            }
            else
            {
                options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            }

            var jsonValue = JsonSerializer.Serialize(value);
            await _distributedCache.SetStringAsync(key, jsonValue, options);
            _logger.LogDebug("Cache set for key: {Key}, expiration: {Expiration}", key, expiration ?? TimeSpan.FromMinutes(30));
        }

        public void Remove(string key)
        {
            _distributedCache.Remove(key);
            _logger.LogDebug("Cache removed for key: {Key}", key);
        }

        public async Task RemoveAsync(string key)
        {
            await _distributedCache.RemoveAsync(key);
            _logger.LogDebug("Cache removed for key: {Key}", key);
        }
    }
}
