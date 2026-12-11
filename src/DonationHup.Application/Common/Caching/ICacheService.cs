namespace DonationHup.Application.Common.Caching
{
    public interface ICacheService
    {
        Task<T?> GetOrCreateAsync<T>(
            string group,
            string key,
            Func<CancellationToken, Task<T?>> factory,
            CancellationToken cancellationToken) where T : class;

        Task InvalidateAsync(string group, CancellationToken cancellationToken);
    }

    public static class CacheGroups
    {
        public const string Campaigns = "campaigns";
        public const string Categories = "categories";
    }

    public interface IInvalidatesCache
    {
        IReadOnlyCollection<string> Groups { get; }
    }
}
