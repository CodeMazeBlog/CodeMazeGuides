using System.Net;
using System.Net.Http.Json;
using JsonExampleProject2;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace IntroductionToSystemTextJson.Tests;

public class WebApiExampleTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private WebApplicationFactory<Program> FactoryWithClientOnTestServer() =>
        factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.AddHttpClient("TestClientController")
                .ConfigurePrimaryHttpMessageHandler(() => factory.Server.CreateHandler())));

    [Fact]
    public async Task WhenGettingTest_ThenAttributesRenameAndIgnoreProperties()
    {
        var client = factory.CreateClient();

        var body = await client.GetStringAsync("/api/Test");

        Assert.Contains("\"state of origin\": \"England\"", body);
        Assert.Contains("\"name\": \"John\"", body);
        Assert.DoesNotContain("3.4", body);
    }

    [Fact]
    public async Task WhenGettingTestClient_ThenGetFromJsonAsyncReadsThePerson()
    {
        var client = FactoryWithClientOnTestServer().CreateClient();

        var person = await client.GetFromJsonAsync<Person>("/api/TestClient");

        Assert.NotNull(person);
        Assert.Equal("John", person.Name);
        Assert.Equal(34, person.Age);
        Assert.Equal("England", person.StateOfOrigin);
        Assert.Equal(2, person.Pets.Count);
    }

    [Fact]
    public async Task WhenPostingToTestClient_ThenPostAsJsonAsyncSendsThePerson()
    {
        var client = FactoryWithClientOnTestServer().CreateClient();
        var person = new Person { Name = "Jane", Age = 29, StateOfOrigin = "Wales" };

        var response = await client.PostAsJsonAsync("/api/TestClient", person);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
