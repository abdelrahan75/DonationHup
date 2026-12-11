using System.Security.Claims;

namespace DonationHup.Application.Common.Interfaces
{
    public interface ICurrentUser
    {
        Guid Id { get; }
        bool IsAdmin { get; }
        ClaimsPrincipal Principal { get; }
    }
}
