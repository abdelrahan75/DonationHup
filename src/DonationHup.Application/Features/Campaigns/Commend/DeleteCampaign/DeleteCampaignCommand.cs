using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonationHup.Application.Features.Campaigns.Commend.DeleteCampaign
{
    public record DeleteCampaignCommand(Guid Id) : IRequest<Result>, IInvalidatesCache
    {
        public IReadOnlyCollection<string> Groups => new[] { CacheGroups.Campaigns };

    }
}
