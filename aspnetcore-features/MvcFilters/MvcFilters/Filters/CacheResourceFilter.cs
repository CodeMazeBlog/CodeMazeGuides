using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MvcFilters.Filters;

public class CacheResourceFilter : IResourceFilter
{
    private static readonly ConcurrentDictionary<string, string> _cache = new();
    private string? _cacheKey;

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var request = context.HttpContext.Request;
        var isLoggedIn = context.HttpContext.User.Identity?.IsAuthenticated == true;

        // All visitors share this cache, so only their common GET responses belong in it.
        if (!HttpMethods.IsGet(request.Method) || isLoggedIn)
        {
            return;
        }

        _cacheKey = $"{request.Path}{request.QueryString}";

        if (_cache.TryGetValue(_cacheKey, out var cachedValue))
        {
            context.Result = new ContentResult() { Content = cachedValue };
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        if (_cacheKey is not null && context.Result is ContentResult { Content: not null } result)
        {
            _cache.TryAdd(_cacheKey, result.Content);
        }
    }
}
