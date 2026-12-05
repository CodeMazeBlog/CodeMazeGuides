using FileScopedTypesInCSharp;

namespace Tests;

public class SourceGeneratorUnitTest
{
    [Fact]
    public void GivenOrderService_WhenPlaceOrder_ThenUsesGeneratedFileScopedLogger()
    {
        // Arrange
        var orderService = new OrderService();

        // Act
        var actualOutput = orderService.PlaceOrder(42);

        // Assert
        Assert.Equal("[OrderService] Order 42 placed", actualOutput);
    }

    [Fact]
    public void GivenOwnOrderServiceLogger_WhenLog_ThenUsesOwnImplementation()
    {
        // Arrange
        var logger = new OrderServiceLogger();

        // Act
        var actualOutput = logger.Log("still here");

        // Assert
        Assert.Equal("Our own logger: still here", actualOutput);
    }
}
