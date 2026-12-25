using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace CompanyEmployees.Client.Tests;

public sealed class ApiTests : IDisposable
{
    private const string EmployeeUri =
        "api/companies/c9d4c053-49b6-410c-bc78-2d54a9991870/employees/80abbca8-664d-4b20-b5de-024705497d4a";

    private readonly InMemoryApi _api = new();
    private readonly HttpClient _client;

    public ApiTests() => _client = _api.CreateClient();

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData("application/json, text/xml", "application/json")]
    [InlineData("text/xml, application/json", "text/xml")]
    [InlineData("application/json; q=0.9, text/xml", "text/xml")]
    public async Task WhenAcceptHeaderHasTwoFormats_ThenHigherQualityOrFirstFormatWins(string accept, string expected)
    {
        _client.DefaultRequestHeaders.Add("Accept", accept);

        using var response = await _client.GetAsync("api/companies");

        Assert.Equal(expected, response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task WhenFormatIsNotSupported_ThenResponseIs406()
    {
        _client.DefaultRequestHeaders.Add("Accept", "application/pdf");

        using var response = await _client.GetAsync("api/companies");

        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }

    [Fact]
    public async Task WhenCreatingCompany_ThenLocationPointsToIt()
    {
        using var response = await _client.PostAsJsonAsync("api/companies",
            new { Name = "Eagle IT Ltd.", Address = "Eagle IT Street 289", Country = "USA" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("Eagle IT Ltd.", await _client.GetStringAsync(response.Headers.Location));
    }

    [Fact]
    public async Task WhenCompanyHasNoName_ThenResponseIs400()
    {
        using var response = await _client.PostAsJsonAsync("api/companies", new { Address = "Eagle IT Street 289" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("""[{ "op": "replace", "path": "/salary", "value": 1 }]""")]
    [InlineData("""[{ "op": "test", "path": "/name", "value": "Jana McLeaf" }]""")]
    [InlineData("""[{ "op": "replace", "path": "/age", "value": "old" }]""")]
    [InlineData("""[{ "op": "remove", "path": "/name" }]""")]
    [InlineData("""{ "name": "Sam Raiden Updated" }""")]
    public async Task WhenPatchCannotBeApplied_ThenResponseIs400AndEmployeeStaysTheSame(string patch)
    {
        using var content = new StringContent(patch, Encoding.UTF8, "application/json-patch+json");

        using var response = await _client.PatchAsync(EmployeeUri, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"name\":\"Sam Raiden\",\"age\":26", await _client.GetStringAsync(EmployeeUri));
    }
}
