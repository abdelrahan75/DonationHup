using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using MediatR;

namespace DonationHup.Application.Features.Donations.query.GetAdminDonations
{
    public class GetAdminDonationsQueryHandler : IRequestHandler<GetAdminDonationsQuery, Result<PagedList<DonationDto>>>
    {
        private readonly IAppDbContext _db;

        public GetAdminDonationsQueryHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<PagedList<DonationDto>>> Handle(GetAdminDonationsQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);

            var source = _db.Donations
                .WithStatus(request.Status)
                .ForCampaign(request.CampaignId)
                .ByDonor(request.DonorId)
                .CreatedBetween(request.From, request.To)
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
