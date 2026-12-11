using System.ComponentModel.DataAnnotations;

namespace DonationHup.Application.Optians
{
    public class CacheOptions
    {
        public const string SectionName = "Cache";

        [Required, RegularExpression("^(Memory|Redis)$")]
        public string Provider { get; set; } = "Memory";

        [Range(1, 1440)]
        public int AbsoluteMinutes { get; set; } = 10;

        [Range(1, 1440)]
        public int SlidingMinutes { get; set; } = 2;

        [Required]
        public string RedisInstanceName { get; set; } = "donationhub:";
    }
}
