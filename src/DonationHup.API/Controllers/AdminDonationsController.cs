using Asp.Versioning;
using DonationHup.API.Models;
using DonationHup.Application.Features.Donations.Commend.MarkDonationSucceeded;
using DonationHup.Application.Features.Donations.query.GetAdminDonations;
using DonationHup.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHup.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/donations")]
    [Authorize(Roles = Roles.Admin)]
    public class AdminDonationsController : ApiController
    {
        public AdminDonationsController(ISender sender) : base(sender) { }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] AdminDonationListRequest r, CancellationToken ct) =>
            Handle(await Sender.Send(new GetAdminDonationsQuery(
                r.Status, r.CampaignId, r.DonorId, r.From, r.To, r.SortBy, r.Descending, r.Page, r.PageSize, Language), ct));

        [HttpPost("{id:guid}/mark-succeeded")]
        public async Task<IActionResult> MarkSucceeded(Guid id, CancellationToken ct) =>
            Handle(await Sender.Send(new MarkDonationSucceededCommand(id, Language), ct));
    }
}
