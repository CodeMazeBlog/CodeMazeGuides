using Microsoft.AspNetCore.Mvc;

namespace MvcFilters.Filters;

public class AddHeaderAttribute : TypeFilterAttribute
{
    public AddHeaderAttribute() : base(typeof(AddHeaderFilter))
    {
    }
}
