using Microsoft.Extensions.DependencyInjection;
using RetryHttpExceptionsWithPolly;

using var httpClient = new HttpClient();

try
{
    await RetryStrategy.ExecuteAsync(httpClient);
}
catch (Exception exception)
{
    Console.WriteLine($"{exception.GetType().Name}: {exception.Message}");
}

try
{
    await CircuitBreakerStrategy.ExecuteAsync(httpClient);
}
catch (Exception exception)
{
    Console.WriteLine($"{exception.GetType().Name}: {exception.Message}");
}

var services = new ServiceCollection();
services.AddUsersClient();

await using var provider = services.BuildServiceProvider();
var usersClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient("users");

using var response = await usersClient.GetAsync("/users");
Console.WriteLine($"HTTP Status Code: {response.StatusCode}");
