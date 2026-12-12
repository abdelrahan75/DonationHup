using DonationHup.Domain.Enum;
using DonationHup.Domain.Entites;
using FluentAssertions;
using Xunit;
using static DonationHub.UnitTests.TestData;

namespace DonationHub.UnitTests
{
    public class DonationDomainTests
    {
        [Theory]
        [InlineData(0.99)]
        [InlineData(10000.01)]
        [InlineData(-5)]
        public void Create_AmountOutsideRange_ReturnsAmountOutOfRange(double amount)
        {
            var result = Donation.Create(Guid.NewGuid(), Guid.NewGuid(), (decimal)amount, 1m, 10000m, Now);

            result.IsFailure.Should().BeTrue();
            result.Error!.Code.Should().Be("Donation.AmountOutOfRange");
        }

        [Theory]
        [InlineData(1.00)]
        [InlineData(10000.00)]
        public void Create_AmountOnTheEdges_IsAccepted(double amount)
        {
            var result = Donation.Create(Guid.NewGuid(), Guid.NewGuid(), (decimal)amount, 1m, 10000m, Now);

            result.IsSuccess.Should().BeTrue();
            result.Value!.Stutes.Should().Be(DonationStutes.Pending);
        }

        [Fact]
        public void EnsureCanAcceptDonation_CompletedCampaign_ReturnsNotActive()
        {
            var campaign = NewCampaign(goal: 100);
            campaign.AddSucceededDonation(100, Now);

            var result = campaign.EnsureCanAcceptDonation(Now);

            result.Error!.Code.Should().Be("Campaign.NotActive");
        }

        [Fact]
        public void EnsureCanAcceptDonation_EndDatePassed_ReturnsNotActive()
        {
            var campaign = NewCampaign(daysToEnd: 10);
            var time = new FixedTimeProvider(Now.AddDays(11));

            var result = campaign.EnsureCanAcceptDonation(time.GetUtcNow().UtcDateTime);

            result.Error!.Code.Should().Be("Campaign.NotActive");
        }

        [Fact]
        public void EnsureCanAcceptDonation_ActiveCampaign_Succeeds()
        {
            NewCampaign().EnsureCanAcceptDonation(Now).IsSuccess.Should().BeTrue();
        }

        [Fact]
        public void MarkSucceeded_PendingDonation_SetsStatusReceiptAndCompletedAt()
        {
            var donation = NewDonation(NewCampaign());

            var result = donation.MarkSucceeded("DN-2026-000001", Now);

            result.IsSuccess.Should().BeTrue();
            donation.Stutes.Should().Be(DonationStutes.Succeeded);
            donation.ReceiptNumber.Should().Be("DN-2026-000001");
            donation.CompletedAt.Should().Be(Now);
        }

        [Fact]
        public void MarkSucceeded_AlreadySucceeded_ReturnsInvalidState()
        {
            var donation = NewDonation(NewCampaign());
            donation.MarkSucceeded("DN-2026-000001", Now);

            var result = donation.MarkSucceeded("DN-2026-000002", Now);

            result.Error!.Code.Should().Be("Donation.InvalidState");
            donation.ReceiptNumber.Should().Be("DN-2026-000001");
        }

        [Fact]
        public void MarkFailed_AfterSuccess_ReturnsInvalidState()
        {
            var donation = NewDonation(NewCampaign());
            donation.MarkSucceeded("DN-2026-000001", Now);

            var result = donation.MarkFailed("card declined");

            result.Error!.Code.Should().Be("Donation.InvalidState");
            donation.Stutes.Should().Be(DonationStutes.Succeeded);
        }

        [Fact]
        public void AddSucceededDonation_ReachingGoal_CompletesCampaign()
        {
            var campaign = NewCampaign(goal: 100);

            campaign.AddSucceededDonation(60, Now);
            campaign.Status.Should().Be(CampaignStutes.Active);

            campaign.AddSucceededDonation(40, Now);
            campaign.Status.Should().Be(CampaignStutes.Completed);
            campaign.RaisedAmount.Should().Be(100);
        }
    }
}

