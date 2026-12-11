using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Categories.Quey.GetCategories
{
    public record GetCategoriesQuery(string? Language = null) : IRequest<Result<List<PublicCategoryDto>>>
    {
    }
}
