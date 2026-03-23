using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Interfaces.Services;

namespace MoviesAPI.Application.Behaviors;

public interface ICacheableQuery
{
    string CacheKey { get; }
    TimeSpan? CacheDuration { get; }
}

public class CachingBehavior<TRequest, TResponse>(
    ICacheService cache,
    ILogger<CachingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICacheableQuery cacheableQuery) return await next();

        if (cache.TryGet<TResponse>(cacheableQuery.CacheKey, out var cached) && cached is not null)
        {
            logger.LogDebug("Cache hit for {CacheKey}", cacheableQuery.CacheKey);
            return cached;
        }

        var response = await next();
        cache.Set(cacheableQuery.CacheKey, response, cacheableQuery.CacheDuration);
        logger.LogDebug("Cache set for {CacheKey}", cacheableQuery.CacheKey);
        return response;
    }
}
