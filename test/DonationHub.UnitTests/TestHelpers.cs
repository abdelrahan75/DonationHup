using DonationHup.Domain.Entites;

namespace DonationHub.UnitTests
{
    // A clock that always returns the same time, so tests are deterministic.
    public class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FixedTimeProvider(DateTime utcNow) => _now = new DateTimeOffset(utcNow, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
    }

    public static class TestData
    {
        public static readonly DateTime Now = new(2026, 11, 21, 12, 0, 0, DateTimeKind.Utc);

        public static Campaign NewCampaign(decimal goal = 1000, int daysToEnd = 10, Guid? ownerId = null) =>
            Campaign.Create("عنوان", "Title", "وصف", "Description",
                goal, Now.AddDays(daysToEnd), Guid.NewGuid(), ownerId ?? Guid.NewGuid(), Now).Value!;

        public static Donation NewDonation(Campaign campaign, Guid? donorId = null, decimal amount = 25m)
        {
            var donation = Donation.Create(campaign.Id, donorId ?? Guid.NewGuid(), amount, 1m, 10000m, Now).Value!;
            typeof(Donation).GetProperty(nameof(Donation.Campaign))!.SetValue(donation, campaign);
            return donation;
        }
    }
}


