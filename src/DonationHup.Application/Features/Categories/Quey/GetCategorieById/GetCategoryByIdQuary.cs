using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Categories.Quey.GetCategorieById
{
    public record GetCategoryByIdQuary(Guid id, string? Language = null) : IRequest<Result<PublicCategoryDto>>
    {
    }
}
