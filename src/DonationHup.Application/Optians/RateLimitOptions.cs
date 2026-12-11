using System.ComponentModel.DataAnnotations;

namespace DonationHup.Application.Optians
{
    public class RateLimitOptions
    {
        public const string SectionName = "RateLimit";

        [Range(1, 100000)]
        public int GlobalPerMinute { get; set; } = 100;

        [Range(1, 100000)]
        public int AuthPerMinute { get; set; } = 10;

        [Range(1, 100000)]
        public int DonationsPerMinute { get; set; } = 20;
    }
}
