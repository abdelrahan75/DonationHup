using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Features.Campaigns;
using MediatR;

namespace DonationHup.Application.Features.Categories.Quey.GetCategorieById
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuary, Result<PublicCategoryDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICacheService _cache;

        public GetCategoryByIdHandler(IAppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Result<PublicCategoryDto>> Handle(GetCategoryByIdQuary request, CancellationToken cancellationToken)
        {
            var arabic = CampaignMapping.IsArabic(request.Language);

            var category = await _cache.GetOrCreateAsync(
                CacheGroups.Categories,
                CacheKeys.CategoryDetails(request.id, arabic),
                async ct =>
                {
                    var query = _db.Categories
                        .Where(c => c.Id == request.id)
                        .Select(c => new PublicCategoryDto(
                            c.Id,
                            arabic ? c.ArName : c.EnName,
                            arabic ? c.ArDescription : c.EnDescription));

                    return await _db.FirstOrDefaultAsync(query, ct);
                },
                cancellationToken);

            return category is null
                ? Result.Failure<PublicCategoryDto>(CategoryErrors.NotFound)
                : Result.Success(category);
        }
    }
}
