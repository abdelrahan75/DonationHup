using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Domain.Enum;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetCampaigns
{
    public class GetCampaignsQueryHandler : IRequestHandler<GetCampaignsQuery, Result<PagedList<CampaignDto>>>
    {
        private readonly IAppDbContext _db;
        private readonly ICacheService _cache;

        public GetCampaignsQueryHandler(IAppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Result<PagedList<CampaignDto>>> Handle(GetCampaignsQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);
            var status = request.Status ?? CampaignStutes.Active;

            var key = CacheKeys.CampaignList(
                arabic, request.Search, request.CategoryId, status,
                request.SortBy, request.Descending, request.Page, request.PageSize);

            var page = await _cache.GetOrCreateAsync(CacheGroups.Campaigns, key, async ct =>
            {
                var source = _db.Campaigns
                    .WithStatus(status)
                    .InCategory(request.CategoryId)
                    .Search(request.Search, arabic)
                    .SortBy(request.SortBy, request.Descending);

                return await _db.ToPagedListAsync(
                    source,
                    c => new CampaignDto(
                        c.Id,
                        arabic ? c.ArName : c.EnName,
                        arabic ? c.ArDescription : c.EnDescription,
                        c.GoalAmount, c.RaisedAmount, c.EndTime, c.CategoryId, c.Status),
                    request.Page, request.PageSize, ct);
            }, cancellationToken);

            return Result.Success(page!);
        }
    }
}
