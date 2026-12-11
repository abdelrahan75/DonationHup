using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Features.Donations.query.GetDonationById
{
    public record GetDonationByIdQuery(Guid Id, string? Language = null) : IRequest<Result<DonationDto>>
    {
    }
}

