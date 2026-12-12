using DonationHup.Application.Common.Caching;
using DonationHup.Application.Optians;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using System.Text.Json;

namespace DonationHub.Infrastructure.Caching
{
    public class DistributedCacheService : ICacheService
    {
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        private readonly IDistributedCache _cache;
        private readonly DonationHup.Application.Optians.CacheOptions _options;
        private readonly ILogger<DistributedCacheService> _logger;

        public DistributedCacheService(
            IDistributedCache cache,
            IOptions<DonationHup.Application.Optians.CacheOptions> options,
            ILogger<DistributedCacheService> logger)
        {
            _cache = cache;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<T?> GetOrCreateAsync<T>(
            string group, string key, Func<CancellationToken, Task<T?>> factory, CancellationToken cancellationToken) where T : class
        {
            string? fullKey = null;

            try
            {
                fullKey = $"{group}:{await GroupToken(group, cancellationToken)}:{key}";
                var cached = await _cache.GetStringAsync(fullKey, cancellationToken);
                if (cached is not null)
                    return JsonSerializer.Deserialize<T>(cached, Json);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache read failed for {Group}. Falling back to the database.", group);
            }

            var value = await factory(cancellationToken);
            if (value is null || fullKey is null)
                return value;

            try
            {
                await _cache.SetStringAsync(fullKey, JsonSerializer.Serialize(value, Json), new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_options.AbsoluteMinutes),
                    SlidingExpiration = TimeSpan.FromMinutes(_options.SlidingMinutes)
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache write failed for {Group}.", group);
            }

            return value;
        }

        public async Task InvalidateAsync(string group, CancellationToken cancellationToken)
        {
            try
            {
                await _cache.SetStringAsync(TokenKey(group), Guid.NewGuid().ToString("N"), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache invalidation failed for {Group}. Entries expire on their own.", group);
            }
        }

        private async Task<string> GroupToken(string group, CancellationToken cancellationToken)
        {
            var token = await _cache.GetStringAsync(TokenKey(group), cancellationToken);
            if (token is not null)
                return token;

            token = Guid.NewGuid().ToString("N");
            await _cache.SetStringAsync(TokenKey(group), token, cancellationToken);
            return token;
        }

        private static string TokenKey(string group) => $"{group}:token";
    }
}
