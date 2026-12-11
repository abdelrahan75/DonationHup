using DonationHup.Application.Common.Paging;
using DonationHup.Domain.Enum;

namespace DonationHup.Application.Common.Caching
{
    public static class CacheKeys
    {
        public static string CampaignList(
            bool arabic, string? search, Guid? categoryId, CampaignStutes? status,
            string? sortBy, bool descending, int page, int pageSize) =>
            $"list:{Lang(arabic)}:{Paging(page, pageSize)}:cat={categoryId}:status={status}:search={search?.Trim().ToLowerInvariant()}:sort={sortBy?.ToLowerInvariant()}:desc={descending}";

        public static string SuccessStories(
            bool arabic, string? search, Guid? categoryId,
            string? sortBy, bool descending, int page, int pageSize) =>
            $"stories:{Lang(arabic)}:{Paging(page, pageSize)}:cat={categoryId}:search={search?.Trim().ToLowerInvariant()}:sort={sortBy?.ToLowerInvariant()}:desc={descending}";

        public static string CampaignDetails(Guid id, bool arabic) =>
            $"details:{Lang(arabic)}:{id}";

        public static string Categories(bool arabic) =>
            $"list:{Lang(arabic)}";

        public static string CategoryDetails(Guid id, bool arabic) =>
            $"details:{Lang(arabic)}:{id}";

        private static string Lang(bool arabic) => arabic ? "ar" : "en";

        private static string Paging(int page, int pageSize) =>
            $"page={PagedListExtensions.NormalizePage(page)}:size={PagedListExtensions.NormalizePageSize(pageSize)}";
    }
}
