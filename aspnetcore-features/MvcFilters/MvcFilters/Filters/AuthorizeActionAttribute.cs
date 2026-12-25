using Microsoft.AspNetCore.Mvc;

namespace MvcFilters.Filters;

public class AuthorizeActionAttribute : TypeFilterAttribute
{
    public AuthorizeActionAttribute(string permission)
        : base(typeof(AuthorizeActionFilter))
    {
        Arguments = new object[] { permission };
    }
}
