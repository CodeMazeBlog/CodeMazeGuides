using Microsoft.AspNetCore.Mvc;

namespace Nlog.API.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        _logger.LogDebug("This is a debug message");
        _logger.LogInformation("This is an info message");
        _logger.LogWarning("This is a warning message");

        try
        {
            throw new InvalidOperationException("The weather station is offline");
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "This is an error message");
        }

        return ["Cool", "Weather"];
    }
}
