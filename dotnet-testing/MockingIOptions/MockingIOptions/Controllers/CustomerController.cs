using Microsoft.AspNetCore.Mvc;
using MockingIOptions.Services;

namespace MockingIOptions.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public string Get() => customerService.GetConnectionString();
}