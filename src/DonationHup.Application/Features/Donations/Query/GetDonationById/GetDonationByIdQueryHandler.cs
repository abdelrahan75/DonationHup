using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using MediatR;

namespace DonationHup.Application.Features.Donations.query.GetDonationById
{
    public class GetDonationByIdQueryHandler : IRequestHandler<GetDonationByIdQuery, Result<DonationDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUser _user;

        public GetDonationByIdQueryHandler(IAppDbContext db, ICurrentUser user)
        {
            _db = db;
            _user = user;
        }

        public async Task<Result<DonationDto>> Handle(GetDonationByIdQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);
            var userId = _user.Id;
            var isAdmin = _user.IsAdmin;

            var query = _db.Donations
                .Where(d => d.Id == request.Id && (isAdmin || d.DonorUserId == userId))
                .Select(d => new DonationDto(
                    d.Id, d.CampaignId,
                    arabic ? d.Campaign.ArName : d.Campaign.EnName,
                    d.DonorUserId, d.Amount, d.Stutes, d.CreatedAt, d.CompletedAt, d.ReceiptNumber));

            var donation = await _db.FirstOrDefaultAsync(query, cancellationToken);

            return donation is null
                ? Result.Failure<DonationDto>(DonationErrors.NotFound)
                : Result.Success(donation);
        }
    }
}

