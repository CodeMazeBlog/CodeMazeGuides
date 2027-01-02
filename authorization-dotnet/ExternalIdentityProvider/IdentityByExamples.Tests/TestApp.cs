using System.Net;
using System.Text.RegularExpressions;
using IdentityByExamples.Models;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityByExamples.Tests;

public partial class TestApp : WebApplicationFactory<Program>
{
    private readonly string _database = Guid.NewGuid().ToString();

    public GoogleBackchannel Google { get; } = new();

    public bool RequireConfirmedEmail { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddDbContext<ApplicationContext>(opt => opt.UseInMemoryDatabase(_database));
            services.Configure<IdentityOptions>(opt => opt.SignIn.RequireConfirmedEmail = RequireConfirmedEmail);
            services.Configure<GoogleOptions>("google", opt =>
            {
                opt.ClientId = "test-client";
                opt.ClientSecret = "test-only";
                opt.BackchannelHttpHandler = Google;
            });
        });
    }

    public HttpClient CreateBrowser() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    public async Task<T> WithUsersAsync<T>(Func<UserManager<User>, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<UserManager<User>>());
    }

    // Clicks the "google" button on the login page and returns the address of the redirect to Google.
    public static async Task<Uri> ClickGoogleAsync(HttpClient browser, string loginPage = "/Account/Login")
    {
        var response = await SubmitAsync(browser, await browser.GetAsync(loginPage), new() { ["provider"] = "google" });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return response.Headers.Location!;
    }

    // Does the whole visit to Google and returns the answer of the ExternalLoginCallback action.
    public async Task<HttpResponseMessage> LogInWithGoogleAsync(HttpClient browser, object account, string loginPage = "/Account/Login")
    {
        Google.Account = account;
        var googleAddress = await ClickGoogleAsync(browser, loginPage);

        return await ReturnFromGoogleAsync(browser, googleAddress, "code=fake-code");
    }

    public static async Task<HttpResponseMessage> ReturnFromGoogleAsync(HttpClient browser, Uri googleAddress, string answer)
    {
        var state = QueryHelpers.ParseQuery(googleAddress.Query)["state"].ToString();
        var signInGoogle = await browser.GetAsync($"/signin-google?{answer}&state={Uri.EscapeDataString(state)}");

        Assert.Equal(HttpStatusCode.Redirect, signInGoogle.StatusCode);
        return await browser.GetAsync(signInGoogle.Headers.Location);
    }

    // Submits the first form in the main part of the page, together with its antiforgery field.
    public static async Task<HttpResponseMessage> SubmitAsync(HttpClient browser, HttpResponseMessage page, Dictionary<string, string> fields)
    {
        var html = await page.Content.ReadAsStringAsync();
        var main = html[html.IndexOf("<main", StringComparison.Ordinal)..];

        var action = WebUtility.HtmlDecode(FormAction().Match(main).Groups[1].Value);
        fields["__RequestVerificationToken"] = AntiforgeryField().Match(main).Groups[1].Value;

        return await browser.PostAsync(action, new FormUrlEncodedContent(fields));
    }

    public static async Task<string?> SignedInUserAsync(HttpClient browser)
    {
        var match = SignedInText().Match(await browser.GetStringAsync("/"));
        return match.Success ? match.Groups[1].Value : null;
    }

    [GeneratedRegex("<form[^>]* action=\"([^\"]*)\"")]
    private static partial Regex FormAction();

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]*)\"")]
    private static partial Regex AntiforgeryField();

    [GeneratedRegex("Signed in as ([^<]*)<")]
    private static partial Regex SignedInText();
}
