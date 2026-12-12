using DonationHup.Application.Common.Exceptions;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Features;
using DonationHup.Application.Features.Campaigns;
using DonationHup.Application.Features.Donations;
using DonationHup.Application.Features.Donations.Commend.CreateDonation;
using DonationHup.Application.Features.Donations.Commend.MarkDonationSucceeded;
using DonationHup.Application.Features.Donations.query.GetDonationById;
using DonationHup.Application.Optians;
using DonationHup.Domain.Entites;
using DonationHup.Domain.Enum;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using static DonationHub.UnitTests.TestData;

namespace DonationHub.UnitTests
{
    public class DonationHandlerTests
    {
        private readonly Mock<IGenericRepository<Campaign>> _campaigns = new();
        private readonly Mock<IGenericRepository<Donation>> _donations = new();
        private readonly Mock<IReceiptNumberGenerator> _receipts = new();
        private readonly Mock<IUnitofWork> _uow = new();
        private readonly Mock<ICurrentUser> _user = new();
        private readonly Mock<IAppDbContext> _db = new();
        private readonly IOptions<DonationOptions> _options = Options.Create(new DonationOptions());
        private readonly Guid _userId = Guid.NewGuid();

        public DonationHandlerTests()
        {
            _user.Setup(u => u.Id).Returns(_userId);
            _receipts.Setup(r => r.NextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(42);
        }

        private CreateDonationCommandHandler CreateHandler() =>
            new(_campaigns.Object, _donations.Object, _uow.Object, _user.Object, _options, new FixedTimeProvider(Now));

        private MarkDonationSucceededCommandHandler MarkHandler(TimeProvider? time = null) =>
            new(_donations.Object, _campaigns.Object, _receipts.Object, _uow.Object,
                time ?? new FixedTimeProvider(Now), NullLogger<MarkDonationSucceededCommandHandler>.Instance);

        private GetDonationByIdQueryHandler QueryHandler(params Donation[] stored)
        {
            _db.Setup(d => d.Donations).Returns(stored.AsQueryable());
            _db.Setup(d => d.FirstOrDefaultAsync(It.IsAny<IQueryable<DonationDto>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((IQueryable<DonationDto> q, CancellationToken _) => q.FirstOrDefault());
            return new GetDonationByIdQueryHandler(_db.Object, _user.Object);
        }

        private (Campaign campaign, Donation donation) PendingDonation(decimal goal = 1000, decimal amount = 25)
        {
            var campaign = NewCampaign(goal);
            var donation = NewDonation(campaign, _userId, amount);
            _donations.Setup(r => r.GetByIdAsync(donation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(donation);
            _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);
            return (campaign, donation);
        }

        [Fact]
        public async Task Create_ActiveCampaign_AddsPendingDonationAndSavesOnce()
        {
            var campaign = NewCampaign();
            _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);

            var result = await CreateHandler().Handle(new CreateDonationCommand(campaign.Id, 25m), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value!.Status.Should().Be(DonationStutes.Pending);
            _donations.Verify(r => r.AddAsync(
                It.Is<Donation>(d => d.DonorUserId == _userId && d.Amount == 25m && d.Stutes == DonationStutes.Pending),
                It.IsAny<CancellationToken>()), Times.Once);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_UnknownCampaign_ReturnsCampaignNotFound()
        {
            _campaigns.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Campaign?)null);

            var result = await CreateHandler().Handle(new CreateDonationCommand(Guid.NewGuid(), 25m), CancellationToken.None);

            result.Error.Should().Be(CampaignErrors.NotFound);
        }

        [Fact]
        public async Task Create_CompletedCampaign_ReturnsNotActiveAndNeverSaves()
        {
            var campaign = NewCampaign(goal: 100);
            campaign.AddSucceededDonation(100, Now);
            _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);

            var result = await CreateHandler().Handle(new CreateDonationCommand(campaign.Id, 25m), CancellationToken.None);

            result.Error.Should().Be(CampaignErrors.NotActive);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Create_AmountAboveMax_ReturnsAmountOutOfRangeAndNeverSaves()
        {
            var campaign = NewCampaign();
            _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);

            var result = await CreateHandler().Handle(new CreateDonationCommand(campaign.Id, 10000.01m), CancellationToken.None);

            result.Error.Should().Be(DonationErrors.AmountOutOfRange);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task GetById_OwnDonation_ReturnsIt()
        {
            var donation = NewDonation(NewCampaign(), _userId);

            var result = await QueryHandler(donation).Handle(new GetDonationByIdQuery(donation.Id), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value!.Id.Should().Be(donation.Id);
        }

        [Fact]
        public async Task GetById_SomeoneElsesDonation_ReturnsDonationNotFound()
        {
            var donation = NewDonation(NewCampaign(), Guid.NewGuid());

            var result = await QueryHandler(donation).Handle(new GetDonationByIdQuery(donation.Id), CancellationToken.None);

            result.Error.Should().Be(DonationErrors.NotFound);
        }

        [Fact]
        public async Task GetById_Admin_CanReadAnyDonation()
        {
            var donation = NewDonation(NewCampaign(), Guid.NewGuid());
            _user.Setup(u => u.IsAdmin).Returns(true);

            var result = await QueryHandler(donation).Handle(new GetDonationByIdQuery(donation.Id), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task MarkSucceeded_PendingDonation_SetsStatusReceiptAndRaisedAmount()
        {
            var (campaign, donation) = PendingDonation(goal: 1000, amount: 25);

            var result = await MarkHandler().Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value!.ReceiptNumber.Should().Be("DN-2026-000042");
            donation.Stutes.Should().Be(DonationStutes.Succeeded);
            donation.CompletedAt.Should().Be(Now);
            campaign.RaisedAmount.Should().Be(25);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task MarkSucceeded_ReachingGoal_CompletesCampaign()
        {
            var (campaign, donation) = PendingDonation(goal: 100, amount: 100);

            await MarkHandler().Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            campaign.Status.Should().Be(CampaignStutes.Completed);
        }

        [Fact]
        public async Task MarkSucceeded_AlreadySucceeded_ReturnsInvalidStateAndNeverSaves()
        {
            var (_, donation) = PendingDonation();
            donation.MarkSucceeded("DN-2026-000001", Now);

            var result = await MarkHandler().Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            result.Error.Should().Be(DonationErrors.InvalidState);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task MarkSucceeded_UnknownDonation_ReturnsDonationNotFound()
        {
            _donations.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Donation?)null);

            var result = await MarkHandler().Handle(new MarkDonationSucceededCommand(Guid.NewGuid()), CancellationToken.None);

            result.Error.Should().Be(DonationErrors.NotFound);
        }

        [Fact]
        public async Task MarkSucceeded_AfterCampaignEnded_StillAcceptsTheMoney()
        {
            var (campaign, donation) = PendingDonation(amount: 25);
            var late = new FixedTimeProvider(Now.AddDays(30));

            var result = await MarkHandler(late).Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            campaign.RaisedAmount.Should().Be(25);
        }

        [Fact]
        public async Task MarkSucceeded_ConcurrencyConflict_ReloadsCampaignAndRetries()
        {
            var (campaign, donation) = PendingDonation();
            _uow.SetupSequence(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ConcurrencyException(new Exception()))
                .ReturnsAsync(1);

            var result = await MarkHandler().Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            _campaigns.Verify(r => r.ReloadAsync(campaign, It.IsAny<CancellationToken>()), Times.Once);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Fact]
        public async Task MarkSucceeded_ConflictOnEveryAttempt_ReturnsConcurrencyConflict()
        {
            var (_, donation) = PendingDonation();
            _uow.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ConcurrencyException(new Exception()));

            var result = await MarkHandler().Handle(new MarkDonationSucceededCommand(donation.Id), CancellationToken.None);

            result.Error.Should().Be(DonationErrors.ConcurrencyConflict);
            _uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Exactly(3));
        }
    }
}

