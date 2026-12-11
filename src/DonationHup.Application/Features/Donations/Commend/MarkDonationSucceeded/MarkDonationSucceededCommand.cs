using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Donations.Commend.MarkDonationSucceeded
{
    public record MarkDonationSucceededCommand(Guid Id, string? Language = null) : IRequest<Result<DonationDto>>, IInvalidatesCache
    {
        public IReadOnlyCollection<string> Groups => new[] { CacheGroups.Campaigns };
    }
}
