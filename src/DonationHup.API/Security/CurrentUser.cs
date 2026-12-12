using DonationHup.Application.Common.Interfaces;
using DonationHup.Domain.Common;
using System.Security.Claims;

namespace DonationHup.API.Security
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentUser(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public ClaimsPrincipal Principal => _accessor.HttpContext?.User ?? new ClaimsPrincipal();

        public Guid Id => Guid.TryParse(Principal.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

        public bool IsAdmin => Principal.IsInRole(Roles.Admin);
    }
}
