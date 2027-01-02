using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace MvcDependencyInjection.Tests;

public partial class TestApp(Action<IServiceCollection>? changeServices = null) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services => changeServices?.Invoke(services));
    }

    public HttpClient CreateBrowser() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    // Opens a page, fills in its form and submits it. Like a browser, it sends only the fields that have a name.
    public static async Task<HttpResponseMessage> SubmitFormAsync(HttpClient browser, string page, Dictionary<string, string> values)
    {
        var html = await browser.GetStringAsync(page);
        var fields = new Dictionary<string, string>();

        foreach (Match field in NamedField().Matches(html))
        {
            var name = field.Groups["name"].Value;
            var initialValue = InitialValue().Match(field.Value).Groups["value"].Value;
            fields[name] = values.GetValueOrDefault(name, WebUtility.HtmlDecode(initialValue));
        }

        return await browser.PostAsync(page, new FormUrlEncodedContent(fields));
    }

    [GeneratedRegex("<(input|select)[^>]* name=\"(?<name>[^\"]+)\"[^>]*>")]
    private static partial Regex NamedField();

    [GeneratedRegex(" value=\"(?<value>[^\"]*)\"")]
    private static partial Regex InitialValue();
}
