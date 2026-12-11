using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Common.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonationHup.Application.Features.Campaigns.Commend.DeleteCampaign
{
    public class DeleteCampaignCommandHandler : IRequestHandler<DeleteCampaignCommand, Result>
    {
        private readonly ICampaignRepository _campaigns;
        private readonly IUnitofWork _unitOfWork;
        private readonly TimeProvider _time;
        private readonly IAuthorizationService _authorization;
        private readonly ICurrentUser _user;

        public DeleteCampaignCommandHandler(
            ICampaignRepository campaigns,
            IUnitofWork unitOfWork,
            TimeProvider time,
            IAuthorizationService authorization,
            ICurrentUser user)
        {
            _campaigns = campaigns;
            _unitOfWork = unitOfWork;
            _time = time;
            _authorization = authorization;
            _user = user;
        }

        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            var campaign = await _campaigns.GetByIdAsync(request.Id, cancellationToken);
            if (campaign is null)
                return Result.Failure(CampaignErrors.NotFound);

            var auth = await _authorization.AuthorizeAsync(_user.Principal, campaign, Policies.CampaignOwner);
            if (!auth.Succeeded)
                return Result.Failure(CampaignErrors.NotFound);

            campaign.SoftDelete(_time.GetUtcNow().UtcDateTime);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return Result.Success();
        }
    }
}
