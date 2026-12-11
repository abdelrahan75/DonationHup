using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetCampaignById
{
    public class GetCampaignByIdQueryHandler : IRequestHandler<GetCampaignByIdQuery, Result<CampaignDetailsDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICacheService _cache;
        private readonly TimeProvider _time;

        public GetCampaignByIdQueryHandler(IAppDbContext db, ICacheService cache, TimeProvider time)
        {
            _db = db;
            _cache = cache;
            _time = time;
        }

        public async Task<Result<CampaignDetailsDto>> Handle(GetCampaignByIdQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);

            var campaign = await _cache.GetOrCreateAsync(
                CacheGroups.Campaigns,
                CacheKeys.CampaignDetails(request.id, arabic),
                async ct =>
                {
                    var query = _db.Campaigns
                        .Where(c => c.Id == request.id)
                        .Select(c => new CampaignDetailsDto(
                            c.Id,
                            arabic ? c.ArName : c.EnName,
                            arabic ? c.ArDescription : c.EnDescription,
                            c.GoalAmount, c.RaisedAmount, c.EndTime, c.CategoryId, c.Status,
                            0, 0));

                    var found = await _db.FirstOrDefaultAsync(query, ct);
                    return found is null
                        ? null
                        : found with { ProgressPercent = CampaignMapping.ProgressPercent(found.RaisedAmount, found.GoalAmount) };
                },
                cancellationToken);

            if (campaign is null)
                return Result.Failure<CampaignDetailsDto>(CampaignErrors.NotFound);

            return Result.Success(campaign with
            {
                DaysLeft = CampaignMapping.DaysLeft(campaign.EndDate, _time.GetUtcNow().UtcDateTime)
            });
        }
    }
}
