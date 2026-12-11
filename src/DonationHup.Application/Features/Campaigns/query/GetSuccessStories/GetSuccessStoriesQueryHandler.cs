using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Domain.Enum;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetSuccessStories
{
    public class GetSuccessStoriesQueryHandler : IRequestHandler<GetSuccessStoriesQuery, Result<PagedList<CampaignDto>>>
    {
        private readonly IAppDbContext _db;
        private readonly ICacheService _cache;

        public GetSuccessStoriesQueryHandler(IAppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Result<PagedList<CampaignDto>>> Handle(GetSuccessStoriesQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);

            var key = CacheKeys.SuccessStories(
                arabic, request.Search, request.CategoryId,
                request.SortBy, request.Descending, request.Page, request.PageSize);

            var page = await _cache.GetOrCreateAsync(CacheGroups.Campaigns, key, async ct =>
            {
                var source = _db.Campaigns
                    .WithStatus(CampaignStutes.Completed)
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
