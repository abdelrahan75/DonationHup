using Asp.Versioning;
using DonationHup.API.Models;
using DonationHup.Application.Features.Donations.Commend.CreateDonation;
using DonationHup.Application.Features.Donations.query.GetDonationById;
using DonationHup.Application.Features.Donations.query.GetMyDonations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHup.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}")]
    [Authorize]
    public class DonationsController : ApiController
    {
        public DonationsController(ISender sender) : base(sender) { }

        [EnableRateLimiting("donations")]
        [HttpPost("campaigns/{campaignId:guid}/donations")]
        public async Task<IActionResult> Create(Guid campaignId, CreateDonationRequest body, CancellationToken ct) =>
            Handle(await Sender.Send(new CreateDonationCommand(campaignId, body.Amount, Language), ct),
                donation => CreatedAtAction(nameof(GetById), new { id = donation.Id }, donation));

        [HttpGet("donations/mine")]
        public async Task<IActionResult> GetMine([FromQuery] DonationListRequest r, CancellationToken ct) =>
            Handle(await Sender.Send(new GetMyDonationsQuery(
                r.Status, r.SortBy, r.Descending, r.Page, r.PageSize, Language), ct));

        [HttpGet("donations/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
            Handle(await Sender.Send(new GetDonationByIdQuery(id, Language), ct));
    }
}
