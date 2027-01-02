using System.Net;
using System.Text.RegularExpressions;

namespace MvcViewsAndLayouts.Tests;

public sealed partial class BookStoreClient : IDisposable
{
    private readonly HttpClient _client;

    public BookStoreClient(BookStoreFactory factory)
    {
        _client = factory.CreateClient(new()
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

        return await ReadPageAsync(response);
    }

    public Task<HttpResponseMessage> PostWithoutFieldAsync(string url, Dictionary<string, string> fields)
        => _client.PostAsync(url, new FormUrlEncodedContent(fields));

    public async Task<HttpResponseMessage> PostFormAsync(string url, Dictionary<string, string> fields, string? formUrl = null)
    {
        var page = await GetPageAsync(formUrl ?? url);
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

    public void Dispose() => _client.Dispose();

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"(?<value>[^\"]+)\"")]
    private static partial Regex AntiforgeryField();
}
