using System.Net;
using System.Net.Http.Json;
using HandlingCommandTimeoutWithDapper.Model;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

public class CompanyLiveTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CompanyLiveTest(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task WhenGetCompanyWithTimeoutInConnectionString_ThenReturnRequestFulfilled()
    {
        const string ExistingCompanyId = "67FBAC34-1EE1-4697-B916-1748861DD275";
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/company/{ExistingCompanyId}");
        var company = await response.Content.ReadFromJsonAsync<Company>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new Guid(ExistingCompanyId), company!.Id);
    }

    [Fact]
    public async Task WhenGetCompaniesWithTimeoutInQueryMultiple_ThenReturnsRequestFulfilled()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/company/timeoutInQueryMultiple");
        var companies = await response.Content.ReadFromJsonAsync<IEnumerable<Company>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEmpty(companies!);
    }

    [Fact]
    public async Task WhenQueryRunsLongerThanCommandTimeout_ThenReturnsGatewayTimeout()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/company/slowQuery");

        Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
    }
}
