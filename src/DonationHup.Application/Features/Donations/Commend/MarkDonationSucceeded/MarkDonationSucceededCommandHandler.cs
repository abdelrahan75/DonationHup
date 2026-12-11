using DonationHup.Application.Common.Exceptions;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using DonationHup.Domain.Entites;
using DonationHup.Domain.Enum;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DonationHup.Application.Features.Donations.Commend.MarkDonationSucceeded
{
    public class MarkDonationSucceededCommandHandler : IRequestHandler<MarkDonationSucceededCommand, Result<DonationDto>>
    {
        private const int MaxAttempts = 3;

        private readonly IGenericRepository<Donation> _donations;
        private readonly IGenericRepository<Campaign> _campaigns;
        private readonly IReceiptNumberGenerator _receipts;
        private readonly IUnitofWork _unitOfWork;
        private readonly TimeProvider _time;
        private readonly ILogger<MarkDonationSucceededCommandHandler> _logger;

        public MarkDonationSucceededCommandHandler(
            IGenericRepository<Donation> donations,
            IGenericRepository<Campaign> campaigns,
            IReceiptNumberGenerator receipts,
            IUnitofWork unitOfWork,
            TimeProvider time,
            ILogger<MarkDonationSucceededCommandHandler> logger)
        {
            _donations = donations;
            _campaigns = campaigns;
            _receipts = receipts;
            _unitOfWork = unitOfWork;
            _time = time;
            _logger = logger;
        }

        public async Task<Result<DonationDto>> Handle(MarkDonationSucceededCommand request, CancellationToken cancellationToken)
        {
            var donation = await _donations.GetByIdAsync(request.Id, cancellationToken);
            if (donation is null)
                return Result.Failure<DonationDto>(DonationErrors.NotFound);

            if (donation.Stutes != DonationStutes.Pending)
                return Result.Failure<DonationDto>(DonationErrors.InvalidState);

            var campaign = await _campaigns.GetByIdAsync(donation.CampaignId, cancellationToken);
            if (campaign is null)
                return Result.Failure<DonationDto>(CampaignErrors.NotFound);

            var now = _time.GetUtcNow().UtcDateTime;

            if (campaign.EnsureCanAcceptDonation(now).IsFailure)
                _logger.LogWarning(
                    "Donation {DonationId} succeeded after campaign {CampaignId} stopped accepting donations. The money was accepted.",
                    donation.Id, campaign.Id);

            var sequence = await _receipts.NextAsync(cancellationToken);
            var marked = donation.MarkSucceeded($"DN-{now.Year}-{sequence:D6}", now);
            if (marked.IsFailure)
                return Result.Failure<DonationDto>(DonationErrors.FromDomain(marked.Error!));

            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                campaign.AddSucceededDonation(donation.Amount, now);

                try
                {
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    var title = CampaignMapping.IsArabic(request.Language) ? campaign.ArName : campaign.EnName;
                    return Result.Success(DonationMapping.ToDto(donation, title));
                }
                catch (ConcurrencyException)
                {
                    _logger.LogInformation(
                        "Concurrent update on campaign {CampaignId}, attempt {Attempt} of {Max}",
                        campaign.Id, attempt, MaxAttempts);

                    await _campaigns.ReloadAsync(campaign, cancellationToken);
                }
            }

            return Result.Failure<DonationDto>(DonationErrors.ConcurrencyConflict);
        }
    }
}