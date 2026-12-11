using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using MediatR;

namespace DonationHup.Application.Features.Categories.Quey.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<List<PublicCategoryDto>>>
    {
        private readonly IAppDbContext _db;
        private readonly ICacheService _cache;

        public GetCategoriesQueryHandler(IAppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Result<List<PublicCategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);

            var categories = await _cache.GetOrCreateAsync(
                CacheGroups.Categories,
                CacheKeys.Categories(arabic),
                async ct =>
                {
                    var query = _db.Categories
                        .OrderBy(c => c.Id)
                        .Select(c => new PublicCategoryDto(
                            c.Id,
                            arabic ? c.ArName : c.EnName,
                            arabic ? c.ArDescription : c.EnDescription));

                    return await _db.ToListAsync(query, ct);
                },
                cancellationToken);

            return Result.Success(categories!);
        }
    }
}
