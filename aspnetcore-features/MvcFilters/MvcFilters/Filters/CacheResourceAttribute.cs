using Microsoft.AspNetCore.Mvc;

namespace MvcFilters.Filters;

public class CacheResourceAttribute : TypeFilterAttribute
{
    public CacheResourceAttribute()
        : base(typeof(CacheResourceFilter))
    {
    }
}
