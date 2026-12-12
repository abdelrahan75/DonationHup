using DonationHup.Application.Common.Caching;
using DonationHup.Application.Optians;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace DonationHub.Infrastructure.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memory;
        private readonly DonationHup.Application.Optians.CacheOptions _options;

        public MemoryCacheService(IMemoryCache memory, IOptions<DonationHup.Application.Optians.CacheOptions> options)
        {
            _memory = memory;
            _options = options.Value;
        }

        public async Task<T?> GetOrCreateAsync<T>(
            string group, string key, Func<CancellationToken, Task<T?>> factory, CancellationToken cancellationToken) where T : class
        {
            var fullKey = $"{group}:{GroupToken(group)}:{key}";

            if (_memory.TryGetValue(fullKey, out T? cached))
                return cached;

            var value = await factory(cancellationToken);
            if (value is null)
                return null;

            _memory.Set(fullKey, value, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_options.AbsoluteMinutes),
                SlidingExpiration = TimeSpan.FromMinutes(_options.SlidingMinutes)
            });

            return value;
        }

        public Task InvalidateAsync(string group, CancellationToken cancellationToken)
        {
            _memory.Set(TokenKey(group), Guid.NewGuid().ToString("N"));
            return Task.CompletedTask;
        }

        private string GroupToken(string group) =>
            _memory.GetOrCreate(TokenKey(group), _ => Guid.NewGuid().ToString("N"))!;

        private static string TokenKey(string group) => $"{group}:token";
    }
}

