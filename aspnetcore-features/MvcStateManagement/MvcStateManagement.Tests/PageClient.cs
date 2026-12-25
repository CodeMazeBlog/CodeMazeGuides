using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MvcStateManagement.Tests;

// Works like a browser: it keeps the cookies and sends the antiforgery field of the page that holds the form.
public sealed partial class PageClient(WebApplicationFactory<Program> factory)
{
    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    public Task<HttpResponseMessage> GetAsync(string url) => _client.GetAsync(url);

    public async Task<string> GetTextAsync(string url)
    {
        var response = await _client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return Text(await response.Content.ReadAsStringAsync());
    }

    public async Task<HttpResponseMessage> PostFormAsync(string pageUrl, string url, Dictionary<string, string> fields)
    {
        var page = await _client.GetStringAsync(pageUrl);
        var token = TokenField().Match(page).Groups[1].Value;

        return await PostAsync(url, new Dictionary<string, string>(fields) { ["__RequestVerificationToken"] = token });
    }

    public Task<HttpResponseMessage> PostAsync(string url, Dictionary<string, string> fields) =>
        _client.PostAsync(url, new FormUrlEncodedContent(fields));

    // The text of the page between <main> and </main>, without tags.
    private static string Text(string html)
    {
        var main = MainElement().Match(html).Groups[1].Value;
        var text = WebUtility.HtmlDecode(Tag().Replace(main, " "));

        return WhiteSpace().Replace(text, " ").Trim();
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenField();

    [GeneratedRegex("<main[^>]*>(.*)</main>", RegexOptions.Singleline)]
    private static partial Regex MainElement();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}
