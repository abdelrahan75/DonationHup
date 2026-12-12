using DonationHup.Domain.Enum;

namespace DonationHup.API.Models
{
    public class CampaignListRequest
    {
        public string? Search { get; set; }
        public Guid? CategoryId { get; set; }
        public CampaignStutes? Status { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class DonationListRequest
    {
        public DonationStutes? Status { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class AdminDonationListRequest : DonationListRequest
    {
        public Guid? CampaignId { get; set; }
        public Guid? DonorId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public record CreateDonationRequest(decimal Amount);
}
