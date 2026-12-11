using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Domain.Enum;
using MediatR;

namespace DonationHup.Application.Features.Donations.query.GetAdminDonations
{
    public record GetAdminDonationsQuery(
        DonationStutes? Status = null,
        Guid? CampaignId = null,
        Guid? DonorId = null,
        DateTime? From = null,
        DateTime? To = null,
        string? SortBy = null,
        bool Descending = true,
        int Page = 1,
        int PageSize = 20,
        string? Language = null) : IRequest<Result<PagedList<DonationDto>>>
    {
    }
}
