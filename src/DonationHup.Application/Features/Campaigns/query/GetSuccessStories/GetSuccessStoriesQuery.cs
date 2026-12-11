using DonationHup.Application.Common.Paging;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Campaigns.query.GetSuccessStories
{
    public record GetSuccessStoriesQuery(
        string? Search = null,
        Guid? CategoryId = null,
        string? SortBy = null,
        bool Descending = false,
        int Page = 1,
        int PageSize = 20,
        string? Language = null) : IRequest<Result<PagedList<CampaignDto>>>
    {
    }
}
