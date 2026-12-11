using DonationHup.Domain.Entites;
using DonationHup.Domain.Enum;

namespace DonationHup.Application.Features.Donations
{
    public static class DonationQueryExtensions
    {
        public static IQueryable<Donation> WithStatus(this IQueryable<Donation> query, DonationStutes? status) =>
            status is null ? query : query.Where(d => d.Stutes == status);

        public static IQueryable<Donation> ForCampaign(this IQueryable<Donation> query, Guid? campaignId) =>
            campaignId is null ? query : query.Where(d => d.CampaignId == campaignId);

        public static IQueryable<Donation> ByDonor(this IQueryable<Donation> query, Guid? donorId) =>
            donorId is null ? query : query.Where(d => d.DonorUserId == donorId);

        public static IQueryable<Donation> CreatedBetween(this IQueryable<Donation> query, DateTime? from, DateTime? to)
        {
            if (from is not null)
                query = query.Where(d => d.CreatedAt >= from);
            if (to is not null)
                query = query.Where(d => d.CreatedAt <= to);
            return query;
        }

        public static IOrderedQueryable<Donation> SortBy(this IQueryable<Donation> query, string? sortBy, bool descending) =>
            (sortBy?.Trim().ToLowerInvariant(), descending) switch
            {
                ("amount", false) => query.OrderBy(d => d.Amount).ThenBy(d => d.Id),
                ("amount", true) => query.OrderByDescending(d => d.Amount).ThenBy(d => d.Id),
                ("createdat", false) => query.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id),
                _ => query.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id)
            };
    }
}
