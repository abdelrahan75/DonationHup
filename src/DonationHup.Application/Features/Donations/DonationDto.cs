using DonationHup.Domain.Entites;
using DonationHup.Domain.Enum;

namespace DonationHup.Application.Features.Donations
{
    public record DonationDto(
        Guid Id,
        Guid CampaignId,
        string CampaignTitle,
        Guid DonorUserId,
        decimal Amount,
        DonationStutes Status,
        DateTime CreatedAt,
        DateTime? CompletedAt,
        string? ReceiptNumber);

    public static class DonationMapping
    {
        public static DonationDto ToDto(Donation donation, string campaignTitle) => new(
            donation.Id, donation.CampaignId, campaignTitle, donation.DonorUserId,
            donation.Amount, donation.Stutes, donation.CreatedAt, donation.CompletedAt, donation.ReceiptNumber);
    }
}
