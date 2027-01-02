using Microsoft.AspNetCore.Mvc;

namespace CodeMazeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ValuesController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hi from {DOMAIN} Web API Template");
    }

#if (EnableContactInfo)
    [HttpGet("about")]
    public IActionResult About()
    {
        return Ok("visit us at https://code-maze.com/about/");
    }
#endif
}
