using Microsoft.AspNetCore.Mvc;

namespace JsonExampleProject2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestClientController(IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetJson()
    {
        var client = httpClientFactory.CreateClient("TestClientController");
        var person = await client.GetFromJsonAsync<Person>("Test");

        return Ok(person);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePerson(Person person)
    {
        var client = httpClientFactory.CreateClient("TestClientController");
        var response = await client.PostAsJsonAsync("Test", person);

        return StatusCode((int)response.StatusCode);
    }
}
