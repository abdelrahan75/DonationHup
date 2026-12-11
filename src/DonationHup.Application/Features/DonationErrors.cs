using DonationHup.Application.Common.Results;
using DonationHup.Domain.Common;

namespace DonationHup.Application.Features
{
    public static class DonationErrors
    {
        public static readonly Error NotFound =
            new("Donation.NotFound", "Donation not found.", ErrorType.NotFound);

        public static readonly Error AmountOutOfRange =
            new("Donation.AmountOutOfRange", "The amount is outside the allowed range.", ErrorType.UnprocessableEntity);

        public static readonly Error InvalidState =
            new("Donation.InvalidState", "The donation is already in a final state.", ErrorType.Conflict);

        public static readonly Error ConcurrencyConflict =
            new("Donation.ConcurrencyConflict", "The campaign is being updated by other donations. Try again.", ErrorType.Conflict);

        public static Error FromDomain(DomainError e) => e.Code switch
        {
            "Donation.AmountOutOfRange" => AmountOutOfRange,
            "Donation.InvalidState" => InvalidState,
            _ => new Error(e.Code, e.Message, ErrorType.UnprocessableEntity)
        };
    }
}
