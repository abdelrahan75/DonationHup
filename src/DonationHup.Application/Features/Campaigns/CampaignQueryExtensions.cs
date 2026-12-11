using DonationHup.Domain.Entites;
using DonationHup.Domain.Enum;

namespace DonationHup.Application.Features.Campaigns
{
    public static class CampaignQueryExtensions
    {
        public static IQueryable<Campaign> Search(this IQueryable<Campaign> query, string? search, bool arabic)
        {
            if (string.IsNullOrWhiteSpace(search))
                return query;

            var term = search.Trim();
            return arabic
                ? query.Where(c => c.ArName.Contains(term))
                : query.Where(c => c.EnName.Contains(term));
        }

        public static IQueryable<Campaign> InCategory(this IQueryable<Campaign> query, Guid? categoryId) =>
            categoryId is null ? query : query.Where(c => c.CategoryId == categoryId);

        public static IQueryable<Campaign> WithStatus(this IQueryable<Campaign> query, CampaignStutes? status) =>
            status is null ? query : query.Where(c => c.Status == status);

        public static IOrderedQueryable<Campaign> SortBy(this IQueryable<Campaign> query, string? sortBy, bool descending) =>
            (sortBy?.Trim().ToLowerInvariant(), descending) switch
            {
                ("enddate", false) => query.OrderBy(c => c.EndTime).ThenBy(c => c.Id),
                ("enddate", true) => query.OrderByDescending(c => c.EndTime).ThenBy(c => c.Id),
                ("raisedamount", false) => query.OrderBy(c => c.RaisedAmount).ThenBy(c => c.Id),
                ("raisedamount", true) => query.OrderByDescending(c => c.RaisedAmount).ThenBy(c => c.Id),
                ("createdat", false) => query.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id),
                _ => query.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)
            };
    }
}

