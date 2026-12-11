using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using MediatR;

namespace DonationHup.Application.Features.Donations.query.GetMyDonations
{
    public class GetMyDonationsQueryHandler : IRequestHandler<GetMyDonationsQuery, Result<PagedList<DonationDto>>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUser _user;

        public GetMyDonationsQueryHandler(IAppDbContext db, ICurrentUser user)
        {
            _db = db;
            _user = user;
        }

        public async Task<Result<PagedList<DonationDto>>> Handle(GetMyDonationsQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);
            var donorId = _user.Id;

            var source = _db.Donations
                .Where(d => d.DonorUserId == donorId)
                .WithStatus(request.Status)
                .SortBy(request.SortBy, request.Descending);

            var page = await _db.ToPagedListAsync(
                source,
                d => new DonationDto(
                    d.Id, d.CampaignId,
                    arabic ? d.Campaign.ArName : d.Campaign.EnName,
                    d.DonorUserId, d.Amount, d.Stutes, d.CreatedAt, d.CompletedAt, d.ReceiptNumber),
                request.Page, request.PageSize, cancellationToken);

            return Result.Success(page);
        }
    }
}
