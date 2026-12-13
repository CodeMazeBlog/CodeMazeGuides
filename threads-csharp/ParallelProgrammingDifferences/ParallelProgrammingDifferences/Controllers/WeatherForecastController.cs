using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace ParallelProgrammingDifferences.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing",
        "Bracing",
        "Chilly",
        "Cool",
        "Mild",
        "Warm",
        "Balmy",
        "Hot",
        "Sweltering",
        "Scorching"
    ];

    [HttpGet("weather-forecast-sequential", Name = "GetWeatherForecastSequential")]
    public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastSequential()
    {
        var result1 = await AsyncMethod();
        var result2 = await AsyncMethod();
        var result3 = await AsyncMethod();

        var result = result1.Concat(result2).Concat(result3);

        return result;
    }

    [HttpGet("weather-forecast-when-all", Name = "GetWeatherForecastWhenAll")]
    public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastWhenAll()
    {
        Console.WriteLine($"GetWeatherForecastWhenAll started on thread: {Environment.CurrentManagedThreadId}");
        var tasks = new List<Task<IEnumerable<WeatherForecast>>>();

        var result1 = AsyncMethod();
        var result2 = AsyncMethod();
        var result3 = AsyncMethod();

        tasks.Add(result1);
        tasks.Add(result2);
        tasks.Add(result3);

        var combinedResults = await Task.WhenAll(tasks);
        var result = combinedResults.SelectMany(cr => cr);

        Console.WriteLine($"GetWeatherForecastWhenAll completed on thread: {Environment.CurrentManagedThreadId}");

        return result;
    }

    [HttpGet("weather-forecast-when-all-task-run", Name = "GetWeatherForecastWhenAllTaskRun")]
    public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastWhenAllTaskRun()
    {
        Console.WriteLine($"GetWeatherForecastWhenAllTaskRun started on thread: {Environment.CurrentManagedThreadId}");

        var result1 = Task.Run(() => AsyncMethod());
        var result2 = Task.Run(() => AsyncMethod());
        var result3 = Task.Run(() => AsyncMethod());

        var combinedResults = await Task.WhenAll(result1, result2, result3);
        var result = combinedResults.SelectMany(cr => cr);

        Console.WriteLine($"GetWeatherForecastWhenAllTaskRun completed on thread: {Environment.CurrentManagedThreadId}");

        return result;
    }

    [HttpGet("weather-forecast-parallel", Name = "GetWeatherForecastParallelForEachAsync")]
    public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastParallelForEachAsync()
    {
        Console.WriteLine($"GetWeatherForecastParallelForEachAsync started on thread: {Environment.CurrentManagedThreadId}");

        ParallelOptions parallelOptions = new()
        {
            MaxDegreeOfParallelism = 3
        };

        var resultBag = new ConcurrentBag<IEnumerable<WeatherForecast>>();

        await Parallel.ForEachAsync(Enumerable.Range(0, 3), parallelOptions, async (index, _) =>
        {
            var result = await AsyncMethod();
            resultBag.Add(result);
        });

        Console.WriteLine($"GetWeatherForecastParallelForEachAsync completed on thread: {Environment.CurrentManagedThreadId}");

        return resultBag.SelectMany(cr => cr);
    }

    [HttpGet("weather-forecast-parallel-task-run", Name = "GetWeatherForecastParallelForEachAsyncTaskRun")]
    public async Task<IEnumerable<WeatherForecast>> GetWeatherForecastParallelForEachAsyncTaskRun()
    {
        Console.WriteLine($"GetWeatherForecastParallelForEachAsyncTaskRun started on thread: {Environment.CurrentManagedThreadId}");

        ParallelOptions parallelOptions = new()
        {
            MaxDegreeOfParallelism = 3
        };

        var resultBag = new ConcurrentBag<IEnumerable<WeatherForecast>>();

        await Parallel.ForEachAsync(Enumerable.Range(0, 3), parallelOptions, async (index, _) =>
        {
            var result = await Task.Run(() => AsyncMethod());
            resultBag.Add(result);
        });

        Console.WriteLine($"GetWeatherForecastParallelForEachAsyncTaskRun completed on thread: {Environment.CurrentManagedThreadId}");

        return resultBag.SelectMany(cr => cr);
    }

    [HttpGet("weather-forecast-parallel-foreach-blocking", Name = "GetWeatherForecastParallelForEachBlocking")]
    public IEnumerable<WeatherForecast> GetWeatherForecastParallelForEachBlocking()
    {
        ParallelOptions parallelOptions = new()
        {
            MaxDegreeOfParallelism = 3
        };

        var resultBag = new ConcurrentBag<IEnumerable<WeatherForecast>>();

        Parallel.ForEach(Enumerable.Range(0, 3), parallelOptions, (index, _) =>
        {
            var result = AsyncMethod().GetAwaiter().GetResult();
            resultBag.Add(result);
        });

        return resultBag.SelectMany(cr => cr);
    }

    [HttpGet("weather-forecast-parallel-foreach-async-void", Name = "GetWeatherForecastParallelForEachAsyncVoid")]
    public IEnumerable<WeatherForecast> GetWeatherForecastParallelForEachAsyncVoid()
    {
        ParallelOptions parallelOptions = new()
        {
            MaxDegreeOfParallelism = 3
        };

        var resultBag = new ConcurrentBag<IEnumerable<WeatherForecast>>();

        Parallel.ForEach(Enumerable.Range(0, 3), parallelOptions, async (index, _) =>
        {
            var result = await AsyncMethod();
            resultBag.Add(result);
        });

        Console.WriteLine($"Parallel.ForEach returned with {resultBag.Count} results in the bag");

        return resultBag.SelectMany(cr => cr);
    }

    private static async Task<IEnumerable<WeatherForecast>> AsyncMethod()
    {
        Console.WriteLine($"AsyncMethod started on thread: {Environment.CurrentManagedThreadId}");

        await Task.Delay(250);

        Console.WriteLine($"AsyncMethod completed on thread: {Environment.CurrentManagedThreadId}");

        return Enumerable.Range(6, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
