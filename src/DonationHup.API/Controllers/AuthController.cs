using Asp.Versioning;
using DonationHup.Application;
using DonationHup.Application.Features.Auth;
using DonationHup.Application.Features.Auth.GetCurrentUser;
using DonationHup.Application.Features.Auth.Login;
using DonationHup.Application.Features.Auth.Logout;
using DonationHup.Application.Features.Auth.Refresh;
using DonationHup.Application.Features.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHup.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : ApiController
    {
        public AuthController(ISender sender) : base(sender) { }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command, ct), user => StatusCode(StatusCodes.Status201Created, user));

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command, ct));

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command, ct));

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command with { UserId = CurrentUserId }, ct));

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken ct) =>
            Handle(await Sender.Send(new GetCurrentUserQuery(CurrentUserId), ct));
    }
    }
