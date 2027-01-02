using HTMLContentString;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("HtmlContentSample/1.0");

var page = await httpClient.GetStringAsync("https://www.wikipedia.org/");

Console.WriteLine(page[..15]);

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHttpClient();

using var host = builder.Build();

var url = "https://www.wikipedia.org/";
var htmlHttp = new HtmlHttp(host.Services.GetRequiredService<IHttpClientFactory>());
var html = await htmlHttp.GetHtmlAsStringAsync(url);

var fruit = """<ul class="list"><li>Apple</li><li>Salt &amp; Pepper</li></ul>""";

Console.WriteLine(string.Join(", ", new HtmlAgility().GetList(fruit)));
Console.WriteLine(string.Join(", ", new HtmlAngle().GetList(fruit)));

await File.WriteAllTextAsync("wikipedia.html", html);

Console.WriteLine(new HtmlAgility().GetTitleFromFile("wikipedia.html"));
Console.WriteLine(new HtmlAngle().GetTitleFromFile("wikipedia.html"));

using var anonymousClient = new HttpClient();

try
{
    await anonymousClient.GetStringAsync(url);
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"The request failed: {ex.StatusCode}");
}
