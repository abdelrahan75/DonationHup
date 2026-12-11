using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetMyCampaigns
{
    public class GetMyCampaignsQueryHandler : IRequestHandler<GetMyCampaignsQuery, Result<PagedList<CampaignAdminDto>>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUser _user;

        public GetMyCampaignsQueryHandler(IAppDbContext db, ICurrentUser user)
        {
            _db = db;
            _user = user;
        }

        public async Task<Result<PagedList<CampaignAdminDto>>> Handle(GetMyCampaignsQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);
            var ownerId = _user.Id;

            var source = _db.Campaigns
                .Where(c => c.CreatedByUserId == ownerId)
                .WithStatus(request.Status)
                .InCategory(request.CategoryId)
                .Search(request.Search, arabic)
                .SortBy(request.SortBy, request.Descending);

            var page = await _db.ToPagedListAsync(
                source,
                c => new CampaignAdminDto(
                    c.Id, c.ArName, c.EnName, c.ArDescription, c.EnDescription,
                    c.GoalAmount, c.RaisedAmount, c.EndTime, c.CategoryId, c.Status, c.RowVersion),
                request.Page, request.PageSize, cancellationToken);

            return Result.Success(page);
        }
    }
}
