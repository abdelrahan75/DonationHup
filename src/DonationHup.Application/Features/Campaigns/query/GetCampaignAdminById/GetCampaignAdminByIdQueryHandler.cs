using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetCampaignAdminById
{
    public class GetCampaignAdminByIdQueryHandler : IRequestHandler<GetCampaignAdminByIdQuery, Result<CampaignAdminDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUser _user;

        public GetCampaignAdminByIdQueryHandler(IAppDbContext db, ICurrentUser user)
        {
            _db = db;
            _user = user;
        }

        public async Task<Result<CampaignAdminDto>> Handle(GetCampaignAdminByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;
            var isAdmin = _user.IsAdmin;

            var query = _db.Campaigns
                .Where(c => c.Id == request.Id && (isAdmin || c.CreatedByUserId == userId))
                .Select(c => new CampaignAdminDto(
                    c.Id, c.ArName, c.EnName, c.ArDescription, c.EnDescription,
                    c.GoalAmount, c.RaisedAmount, c.EndTime, c.CategoryId, c.Status, c.RowVersion));

            var campaign = await _db.FirstOrDefaultAsync(query, cancellationToken);

            return campaign is null
                ? Result.Failure<CampaignAdminDto>(CampaignErrors.NotFound)
                : Result.Success(campaign);
        }
    }
}
