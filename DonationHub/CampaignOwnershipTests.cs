using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Security;
using DonationHup.Application.Features.Campaigns;
using DonationHup.Application.Features.Campaigns.Commend.DeleteCampaign;
using DonationHup.Application.Features.Campaigns.Commend.UpdateCampaign;
using DonationHup.Domain.Common;
using DonationHup.Domain.Entites;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Moq;
using System.Security.Claims;
using Xunit;
using static DonationHub.UnitTests.TestData;

namespace DonationHub.UnitTests
{
    public class CampaignOwnershipTests
    {
        private static ClaimsPrincipal UserWith(Guid id, string role) =>
            new(new ClaimsIdentity(
                new[] { new Claim("sub", id.ToString()), new Claim("role", role) },
                "test", "sub", "role"));

        private static async Task<bool> Authorize(ClaimsPrincipal user, Campaign campaign)
        {
            var requirement = new CampaignOwnershipRequirement();
            var context = new AuthorizationHandlerContext(new[] { requirement }, user, campaign);
            await new CampaignOwnershipHandler().HandleAsync(context);
            return context.HasSucceeded;
        }

        [Fact]
        public async Task Owner_IsAllowed()
        {
            var ownerId = Guid.NewGuid();
            var campaign = NewCampaign(ownerId: ownerId);

            (await Authorize(UserWith(ownerId, Roles.CampaignManager), campaign)).Should().BeTrue();
        }

        [Fact]
        public async Task AnotherManager_IsDenied()
        {
            var campaign = NewCampaign(ownerId: Guid.NewGuid());

            (await Authorize(UserWith(Guid.NewGuid(), Roles.CampaignManager), campaign)).Should().BeFalse();
        }

        [Fact]
        public async Task Admin_IsAllowedOnAnyCampaign()
        {
            var campaign = NewCampaign(ownerId: Guid.NewGuid());

            (await Authorize(UserWith(Guid.NewGuid(), Roles.Admin), campaign)).Should().BeTrue();
        }

        [Fact]
        public async Task Anonymous_IsDenied()
        {
            var campaign = NewCampaign();

            (await Authorize(new ClaimsPrincipal(new ClaimsIdentity()), campaign)).Should().BeFalse();
        }

        [Fact]
        public async Task Update_NotTheOwner_ReturnsSameNotFoundAndNeverSaves()
        {
            var campaign = NewCampaign();
            var campaigns = new Mock<ICampaignRepository>();
            var categories = new Mock<IGenericRepository<Category>>();
            var uow = new Mock<IUnitofWork>();
            var auth = new Mock<IAuthorizationService>();
            var user = new Mock<ICurrentUser>();
            user.Setup(u => u.Principal).Returns(new ClaimsPrincipal());
            campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);
            auth.Setup(a => a.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), campaign, Policies.CampaignOwner))
                .ReturnsAsync(AuthorizationResult.Failed());
            var handler = new UpdateCampaignCommandHandler(
                campaigns.Object, categories.Object, uow.Object, new FixedTimeProvider(Now), auth.Object, user.Object);
            var command = new UpdateCampaignCommand("ع", "T", "و", "D", 1000, Now.AddDays(10), campaign.CategoryId, new byte[] { 1 }) { Id = campaign.Id };

            var result = await handler.Handle(command, CancellationToken.None);

            result.Error.Should().Be(CampaignErrors.NotFound);
            uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Delete_NotTheOwner_ReturnsSameNotFoundAndKeepsCampaign()
        {
            var campaign = NewCampaign();
            var campaigns = new Mock<ICampaignRepository>();
            var uow = new Mock<IUnitofWork>();
            var auth = new Mock<IAuthorizationService>();
            var user = new Mock<ICurrentUser>();
            user.Setup(u => u.Principal).Returns(new ClaimsPrincipal());
            campaigns.Setup(r => r.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>())).ReturnsAsync(campaign);
            auth.Setup(a => a.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), campaign, Policies.CampaignOwner))
                .ReturnsAsync(AuthorizationResult.Failed());
            var handler = new DeleteCampaignCommandHandler(
                campaigns.Object, uow.Object, new FixedTimeProvider(Now), auth.Object, user.Object);

            var result = await handler.Handle(new DeleteCampaignCommand(campaign.Id), CancellationToken.None);

            result.Error.Should().Be(CampaignErrors.NotFound);
            campaign.IsDeleted.Should().BeFalse();
            uow.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}

