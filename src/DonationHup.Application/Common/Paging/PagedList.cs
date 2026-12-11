using DonationHup.Application.Common.Interfaces;
using System.Linq.Expressions;

namespace DonationHup.Application.Common.Paging
{
    public class PagedList<T>
    {
        public PagedList(List<T> items, int page, int pageSize, int totalCount)
        {
            Items = items;
            Page = page;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        public List<T> Items { get; }
        public int Page { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public static class PagedListExtensions
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 50;

        public static int NormalizePage(int page) => Math.Max(page, 1);

        public static int NormalizePageSize(int pageSize) =>
            pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

        public static async Task<PagedList<TDto>> ToPagedListAsync<TSource, TDto>(
            this IAppDbContext db,
            IQueryable<TSource> source,
            Expression<Func<TSource, TDto>> selector,
            int page,
            int pageSize,
            CancellationToken cancellationToken) where TDto : class
        {
            page = NormalizePage(page);
            pageSize = NormalizePageSize(pageSize);

            var totalCount = await db.CountAsync(source, cancellationToken);

            var pageQuery = source
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(selector);

            var items = await db.ToListAsync(pageQuery, cancellationToken);
            return new PagedList<TDto>(items, page, pageSize, totalCount);
        }
    }
}
