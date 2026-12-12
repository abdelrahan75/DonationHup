using Asp.Versioning;
using DonationHup.API.Models;
using DonationHup.Application.Features.Campaigns.Commend.CreateCampaigns;
using DonationHup.Application.Features.Campaigns.Commend.DeleteCampaign;
using DonationHup.Application.Features.Campaigns.Commend.UpdateCampaign;
using DonationHup.Application.Features.Campaigns.query.GetCampaignAdminById;
using DonationHup.Application.Features.Campaigns.query.GetCampaignById;
using DonationHup.Application.Features.Campaigns.query.GetCampaigns;
using DonationHup.Application.Features.Campaigns.query.GetMyCampaigns;
using DonationHup.Application.Features.Campaigns.query.GetSuccessStories;
using DonationHup.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHup.API.Controllers
{
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/campaigns")]
    public class CampaignsController : ApiController
    {
        private const string StaffRoles = Roles.Admin + "," + Roles.CampaignManager;

        public CampaignsController(ISender sender) : base(sender) { }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CampaignListRequest r, CancellationToken ct) =>
            Handle(await Sender.Send(new GetCampaignsQuery(
                r.Search, r.CategoryId, r.Status, r.SortBy, r.Descending, r.Page, r.PageSize, Language), ct));

        [AllowAnonymous]
        [HttpGet("success-stories")]
        public async Task<IActionResult> GetSuccessStories([FromQuery] CampaignListRequest r, CancellationToken ct) =>
            Handle(await Sender.Send(new GetSuccessStoriesQuery(
                r.Search, r.CategoryId, r.SortBy, r.Descending, r.Page, r.PageSize, Language), ct));

        [Authorize(Roles = StaffRoles)]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine([FromQuery] CampaignListRequest r, CancellationToken ct) =>
            Handle(await Sender.Send(new GetMyCampaignsQuery(
                r.Search, r.CategoryId, r.Status, r.SortBy, r.Descending, r.Page, r.PageSize, Language), ct));

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
            Handle(await Sender.Send(new GetCampaignByIdQuery(id, Language), ct));

        [Authorize(Roles = StaffRoles)]
        [HttpGet("{id:guid}/admin")]
        public async Task<IActionResult> GetAdminById(Guid id, CancellationToken ct) =>
            Handle(await Sender.Send(new GetCampaignAdminByIdQuery(id), ct));

        [Authorize(Roles = StaffRoles)]
        [HttpPost]
        public async Task<IActionResult> Create(CreateCampaignCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command with { UserId = CurrentUserId }, ct),
                campaign => CreatedAtAction(nameof(GetById), new { id = campaign.Id }, campaign));

        [Authorize(Roles = StaffRoles)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateCampaignCommand command, CancellationToken ct) =>
            Handle(await Sender.Send(command with { Id = id }, ct));

        [Authorize(Roles = StaffRoles)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
            Handle(await Sender.Send(new DeleteCampaignCommand(id), ct));
    }
}

