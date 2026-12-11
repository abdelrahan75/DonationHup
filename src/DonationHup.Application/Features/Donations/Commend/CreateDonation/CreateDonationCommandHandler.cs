using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using DonationHup.Application.Optians;
using DonationHup.Domain.Entites;
using MediatR;
using Microsoft.Extensions.Options;

namespace DonationHup.Application.Features.Donations.Commend.CreateDonation
{
    public class CreateDonationCommandHandler : IRequestHandler<CreateDonationCommand, Result<DonationDto>>
    {
        private readonly IGenericRepository<Campaign> _campaigns;
        private readonly IGenericRepository<Donation> _donations;
        private readonly IUnitofWork _unitOfWork;
        private readonly ICurrentUser _user;
        private readonly IOptions<DonationOptions> _options;
        private readonly TimeProvider _time;

        public CreateDonationCommandHandler(
            IGenericRepository<Campaign> campaigns,
            IGenericRepository<Donation> donations,
            IUnitofWork unitOfWork,
            ICurrentUser user,
            IOptions<DonationOptions> options,
            TimeProvider time)
        {
            _campaigns = campaigns;
            _donations = donations;
            _unitOfWork = unitOfWork;
            _user = user;
            _options = options;
            _time = time;
        }

        public async Task<Result<DonationDto>> Handle(CreateDonationCommand request, CancellationToken cancellationToken)
        {
            var campaign = await _campaigns.GetByIdAsync(request.CampaignId, cancellationToken);
            if (campaign is null)
                return Result.Failure<DonationDto>(CampaignErrors.NotFound);

            var now = _time.GetUtcNow().UtcDateTime;

            var canAccept = campaign.EnsureCanAcceptDonation(now);
            if (canAccept.IsFailure)
                return Result.Failure<DonationDto>(CampaignErrors.FromDomain(canAccept.Error!));

            var limits = _options.Value;
            var created = Donation.Create(campaign.Id, _user.Id, request.Amount, limits.MinAmount, limits.MaxAmount, now);
            if (created.IsFailure)
                return Result.Failure<DonationDto>(DonationErrors.FromDomain(created.Error!));

            var donation = created.Value!;
            await _donations.AddAsync(donation, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var title = CampaignMapping.IsArabic(request.Language) ? campaign.ArName : campaign.EnName;
            return Result.Success(DonationMapping.ToDto(donation, title));
        }
    }
}
