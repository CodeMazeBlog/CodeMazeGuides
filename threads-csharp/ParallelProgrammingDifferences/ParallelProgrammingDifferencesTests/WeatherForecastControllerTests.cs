using ParallelProgrammingDifferences.Controllers;
using Xunit;

namespace ParallelProgrammingDifferencesTests;

public class WeatherForecastControllerTests
{
    [Fact]
    public async Task WhenGetWeatherForecastSequential_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = await controller.GetWeatherForecastSequential();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public async Task WhenGetWeatherForecastParallelForEachAsync_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = await controller.GetWeatherForecastParallelForEachAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public async Task WhenGetWeatherForecastParallelForEachAsyncTaskRun_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = await controller.GetWeatherForecastParallelForEachAsyncTaskRun();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public async Task WhenGetWeatherForecastTaskWhenAll_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = await controller.GetWeatherForecastWhenAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public async Task WhenGetWeatherForecastTaskWhenAllTaskRun_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = await controller.GetWeatherForecastWhenAllTaskRun();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public void WhenGetWeatherForecastParallelForEachBlocking_ThenShouldReturnMergedResults()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = controller.GetWeatherForecastParallelForEachBlocking();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15, result.Count());
    }

    [Fact]
    public void WhenGetWeatherForecastParallelForEachAsyncVoid_ThenReturnsBeforeTheWorkFinishes()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = controller.GetWeatherForecastParallelForEachAsyncVoid();

        // Assert
        Assert.True(result.Count() < 15);
    }
}
