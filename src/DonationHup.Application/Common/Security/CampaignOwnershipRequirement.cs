using DonationHup.Domain.Common;
using DonationHup.Domain.Entites;
using Microsoft.AspNetCore.Authorization;

namespace DonationHup.Application.Common.Security
{
    public class CampaignOwnershipRequirement : IAuthorizationRequirement
    {
    }

    public class CampaignOwnershipHandler : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            CampaignOwnershipRequirement requirement,
            Campaign campaign)
        {
            var isOwner = Guid.TryParse(context.User.FindFirst("sub")?.Value, out var userId)
                && userId == campaign.CreatedByUserId;

            if (isOwner || context.User.IsInRole(Roles.Admin))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
