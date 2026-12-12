using BackgroundServiceExecuteAsyncAndStartAsync.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using Tests.StartUps;

namespace Tests;

[TestClass]
public class IntegrationTests
{
    [TestMethod]
    public async Task GivenAStockPriceAppWithBackgroundService_WhenApiIsCalled_ThenDataIsPresent()
    {
        //Arrange
        using var host = await new HostBuilder()
            .ConfigureWebHost(webBuilder => webBuilder
                .UseTestServer()
                .UseEnvironment("Development")
                .UseStartup<StockPricesStartUp>())
            .StartAsync();

        using var client = host.GetTestClient();

        // Act
        // ExecuteAsync() runs in the background, so poll until its first batch is stored
        StockPrice[] stocks = [];
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (stocks.Length == 0 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(50);
            var response = await client.GetAsync("/api/stockprice");
            response.EnsureSuccessStatusCode();
            string actualContent = await response.Content.ReadAsStringAsync();
            stocks = JsonSerializer.Deserialize<StockPrice[]>(actualContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        }

        //Assert
        Assert.IsTrue(stocks.Length > 0);
    }
}
