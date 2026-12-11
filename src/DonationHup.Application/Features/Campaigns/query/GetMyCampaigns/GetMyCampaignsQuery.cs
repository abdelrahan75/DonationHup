using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using DonationHup.Domain.Enum;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetMyCampaigns
{
    public record GetMyCampaignsQuery(
        string? Search = null,
        Guid? CategoryId = null,
        CampaignStutes? Status = null,
        string? SortBy = null,
        bool Descending = false,
        int Page = 1,
        int PageSize = 20,
        string? Language = null) : IRequest<Result<PagedList<CampaignAdminDto>>>
    {
    }
}
