using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Donations.Commend.CreateDonation
{
    public record CreateDonationCommand(Guid CampaignId, decimal Amount, string? Language = null) : IRequest<Result<DonationDto>>
    {
    }
}
