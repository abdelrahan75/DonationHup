using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Results;
using MediatR;

namespace DonationHup.Application.Common.Behavior
{
    public class CacheInvalidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull, IInvalidatesCache
        where TResponse : Result
    {
        private readonly ICacheService _cache;

        public CacheInvalidationBehavior(ICacheService cache)
        {
            _cache = cache;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();

            if (response.IsSuccess)
            {
                foreach (var group in request.Groups)
                    await _cache.InvalidateAsync(group, cancellationToken);
            }

            return response;
        }
    }
}
