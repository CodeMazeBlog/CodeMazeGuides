using AutoFacImplementationWeb.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AutoFacImplementationWeb.Controllers;

// Autofac fills a required property without PropertiesAutowired().
[Route("api/[controller]")]
[ApiController]
public class RequiredStringHelperController : ControllerBase
{
    public required IStringBusiness StringBusiness { get; set; }

    [HttpGet]
    [Route("getUpperCase/{fullName}")]
    public string GetUpperCase(string fullName)
    {
        var upper = StringBusiness.StringToUpper(fullName);

        return upper;
    }
}
