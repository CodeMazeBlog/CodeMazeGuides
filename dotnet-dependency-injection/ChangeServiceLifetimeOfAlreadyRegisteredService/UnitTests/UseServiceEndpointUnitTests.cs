using System.Net;
using ChangeServiceLifetimeOfAlreadyRegisteredService;
using ChangeServiceLifetimeOfAlreadyRegisteredService.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace UnitTests;

public class UseServiceEndpointUnitTests
{
    [Fact]
    public async Task GivenDevelopment_WhenResolvedInTwoScopes_ThenLocalDevelopmentServiceIsShared()
    {
        await using var factory = CreateFactory("Development");

        var (first, second) = ResolveInTwoScopes(factory);

        Assert.IsType<LocalDevelopmentService>(first);
        Assert.Same(first, second);
    }

    [Fact]
    public async Task GivenProduction_WhenResolvedInTwoScopes_ThenDefaultServiceIsCreatedTwice()
    {
        await using var factory = CreateFactory("Production");

        var (first, second) = ResolveInTwoScopes(factory);

        Assert.IsType<DefaultService>(first);
        Assert.NotSame(first, second);
    }

    [Fact]
    public async Task GivenConfigureTestServices_WhenReplaced_ThenFakeServiceIsUsed()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.ReplaceWithScoped<IService, FakeService>()));

        var response = await factory.CreateClient().GetAsync("/use-service");
        var (first, _) = ResolveInTwoScopes(factory);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.IsType<FakeService>(first);
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment)
        => new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment(environment));

    private static (IService First, IService Second) ResolveInTwoScopes(WebApplicationFactory<Program> factory)
    {
        using var firstScope = factory.Services.CreateScope();
        using var secondScope = factory.Services.CreateScope();

        return (firstScope.ServiceProvider.GetRequiredService<IService>(),
            secondScope.ServiceProvider.GetRequiredService<IService>());
    }
}
