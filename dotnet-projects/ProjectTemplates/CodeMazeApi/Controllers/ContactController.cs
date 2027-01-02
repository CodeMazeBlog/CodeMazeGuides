using Microsoft.AspNetCore.Mvc;

namespace CodeMazeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("visit us at https://code-maze.com/contact/");
    }
}
