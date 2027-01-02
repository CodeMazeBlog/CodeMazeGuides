using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace RetryHttpExceptionsWithPolly;

public static class UsersClientExtensions
{
    public static IHttpClientBuilder AddUsersClient(this IServiceCollection services)
    {
        var clientBuilder = services.AddHttpClient("users", client =>
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com"));

        clientBuilder.AddStandardResilienceHandler(options =>
            options.Retry.DisableForUnsafeHttpMethods());

        return clientBuilder;
    }
}
