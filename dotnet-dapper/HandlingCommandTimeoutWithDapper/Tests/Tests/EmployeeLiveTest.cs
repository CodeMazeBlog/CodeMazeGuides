using System.Net;
using System.Net.Http.Json;
using HandlingCommandTimeoutWithDapper.Model;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

public class EmployeeLiveTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public EmployeeLiveTest(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task WhenGetEmployeesWithGlobalTimeout_ThenReturnsRequestFulfilled()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/employee/globalTimeout");
        var employees = await response.Content.ReadFromJsonAsync<IEnumerable<Employee>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEmpty(employees!);
    }
}
