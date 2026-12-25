using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MvcGettingStarted.Tests;

public sealed partial class BookStoreClient : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public BookStoreClient()
    {
        // The page formats prices and dates with the culture of the server.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });
    }

    public Task<HttpResponseMessage> GetAsync(string url) => _client.GetAsync(url);

    public async Task<string> GetPageAsync(string url)
    {
        var response = await _client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    public Task<HttpResponseMessage> PostWithoutFieldAsync(string url, Dictionary<string, string> fields)
        => _client.PostAsync(url, new FormUrlEncodedContent(fields));

    public async Task<HttpResponseMessage> PostFormAsync(string url, Dictionary<string, string> fields)
    {
        var page = await GetPageAsync(url);
        var field = AntiforgeryField().Match(page);

        var form = new Dictionary<string, string>(fields)
        {
            ["__RequestVerificationToken"] = field.Groups["value"].Value
        };

        return await _client.PostAsync(url, new FormUrlEncodedContent(form));
    }

    public static async Task<string> ReadPageAsync(HttpResponseMessage response)
        => WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

    public static string? ErrorFor(string page, string property)
    {
        var match = Regex.Match(page, $"""<span class="text-danger field-validation-error" data-valmsg-for="{property}"[^>]*>(?<text>[^<]*)</span>""");

        return match.Success ? match.Groups["text"].Value : null;
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"(?<value>[^\"]+)\"")]
    private static partial Regex AntiforgeryField();
}
