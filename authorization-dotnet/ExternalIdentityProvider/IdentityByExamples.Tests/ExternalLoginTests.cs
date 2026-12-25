using System.Net;
using IdentityByExamples.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace IdentityByExamples.Tests;

public class ExternalLoginTests
{
    private const string Password = "Sample-Only-2026";

    private static object Account(string email, object? verified, string id = "google-1") =>
        new { sub = id, name = "Mark Smith", given_name = "Mark", family_name = "Smith", email, email_verified = verified };

    [Fact]
    public async Task LoginPage_ShowsTheGoogleButton()
    {
        using var app = new TestApp();

        var html = await app.CreateBrowser().GetStringAsync("/Account/Login");

        Assert.Contains("Use different service for log in:", html);
        Assert.Contains("value=\"google\" name=\"provider\"", html);
    }

    [Fact]
    public async Task GoogleButton_RedirectsToGoogle_WithTheSignInGoogleAddress()
    {
        using var app = new TestApp();

        var address = await TestApp.ClickGoogleAsync(app.CreateBrowser());
        var query = QueryHelpers.ParseQuery(address.Query);

        Assert.Equal("https://accounts.google.com/o/oauth2/v2/auth", address.GetLeftPart(UriPartial.Path));
        Assert.Equal("test-client", query["client_id"]);
        Assert.Equal("https://localhost/signin-google", query["redirect_uri"]);
        Assert.Equal("openid profile email", query["scope"]);
    }

    [Fact]
    public async Task NewUser_GetsAnAccountWithTheVerifiedEmail_AndTheGoogleLogin()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var page = await app.LogInWithGoogleAsync(browser, Account("mark@example.com", true));
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("account with <strong>mark@example.com</strong>", html);
        Assert.DoesNotContain("type=\"password\"", html);

        var answer = await TestApp.SubmitAsync(browser, page, []);
        await browser.GetAsync(answer.Headers.Location);

        Assert.Equal("mark@example.com", await TestApp.SignedInUserAsync(browser));
        var user = await app.WithUsersAsync(users => users.FindByLoginAsync("google", "google-1"));
        Assert.Equal("mark@example.com", user!.Email);
        Assert.True(user.EmailConfirmed);
        Assert.Null(user.PasswordHash);
    }

    [Fact]
    public async Task SecondLogin_SkipsTheForm_AlsoWhenAConfirmedEmailIsRequired()
    {
        using var app = new TestApp { RequireConfirmedEmail = true };
        var browser = app.CreateBrowser();
        var page = await app.LogInWithGoogleAsync(browser, Account("mark@example.com", true));
        await TestApp.SubmitAsync(browser, page, []);

        var secondBrowser = app.CreateBrowser();
        var answer = await app.LogInWithGoogleAsync(secondBrowser, Account("mark@example.com", true), "/Account/Login?returnUrl=%2FHome%2FPrivacy");

        Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.Equal("/Home/Privacy", answer.Headers.Location!.ToString());
        Assert.Equal("mark@example.com", await TestApp.SignedInUserAsync(secondBrowser));
    }

    [Fact]
    public async Task ExistingUser_WithTheRightPassword_GetsTheGoogleLogin()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var page = await app.LogInWithGoogleAsync(browser, Account("anna@example.com", true));
        Assert.Contains("type=\"password\"", await page.Content.ReadAsStringAsync());
        var answer = await TestApp.SubmitAsync(browser, page, new() { ["Password"] = Password });
        await browser.GetAsync(answer.Headers.Location);

        Assert.Equal("anna@example.com", await TestApp.SignedInUserAsync(browser));
        Assert.Equal(1, await CountLoginsAsync(app, "anna@example.com"));
    }

    [Fact]
    public async Task ExistingUser_WithAWrongPassword_IsNotSignedIn_AndIsLockedOutAfterFiveAttempts()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();
        var page = await app.LogInWithGoogleAsync(browser, Account("anna@example.com", true));

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            page = await TestApp.SubmitAsync(browser, page, new() { ["Password"] = "wrong" });
            Assert.Contains(attempt < 5 ? "Invalid Login Attempt" : "The account is locked out", await page.Content.ReadAsStringAsync());
        }

        page = await TestApp.SubmitAsync(browser, page, new() { ["Password"] = Password });
        Assert.Contains("The account is locked out", await page.Content.ReadAsStringAsync());
        Assert.Null(await TestApp.SignedInUserAsync(browser));
        Assert.Equal(0, await CountLoginsAsync(app, "anna@example.com"));
    }

    [Fact]
    public async Task EmailTypedIntoTheRequest_IsIgnored()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();
        var page = await app.LogInWithGoogleAsync(browser, Account("mark@example.com", true));

        var answer = await TestApp.SubmitAsync(browser, page, new() { ["Email"] = "anna@example.com" });
        await browser.GetAsync(answer.Headers.Location);

        Assert.Equal("mark@example.com", await TestApp.SignedInUserAsync(browser));
        Assert.Equal(0, await CountLoginsAsync(app, "anna@example.com"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public async Task UnverifiedEmail_GetsAnError_AndNoAccount(bool? verified)
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var page = await app.LogInWithGoogleAsync(browser, Account("mark@example.com", verified));

        Assert.Contains("The external provider didn&#x27;t verify your email address", await page.Content.ReadAsStringAsync());
        Assert.Null(await app.WithUsersAsync(users => users.FindByEmailAsync("mark@example.com")));
    }

    [Fact]
    public async Task LockedOutUser_IsNotSignedInWithGoogle()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();
        await TestApp.SubmitAsync(browser, await app.LogInWithGoogleAsync(browser, Account("mark@example.com", true)), []);
        await app.WithUsersAsync(async users => await users.SetLockoutEndDateAsync(
            (await users.FindByEmailAsync("mark@example.com"))!, DateTimeOffset.UtcNow.AddHours(1)));

        var secondBrowser = app.CreateBrowser();
        var page = await app.LogInWithGoogleAsync(secondBrowser, Account("mark@example.com", true));

        Assert.Contains("The account is locked out", await page.Content.ReadAsStringAsync());
        Assert.Null(await TestApp.SignedInUserAsync(secondBrowser));
    }

    [Fact]
    public async Task CancelOnTheGooglePage_LeadsBackToTheLoginPage()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();
        var googleAddress = await TestApp.ClickGoogleAsync(browser);

        var answer = await TestApp.ReturnFromGoogleAsync(browser, googleAddress, "error=access_denied");

        Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.Equal("/Account/Login", answer.Headers.Location!.ToString());
    }

    [Fact]
    public async Task CancelAfterAnUnfinishedForm_LeadsToTheLoginPage_AndNotToTheOldForm()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();
        var form = await app.LogInWithGoogleAsync(browser, Account("mark@example.com", true));
        Assert.Contains("External provider registration", await form.Content.ReadAsStringAsync());

        var googleAddress = await TestApp.ClickGoogleAsync(browser);
        var answer = await TestApp.ReturnFromGoogleAsync(browser, googleAddress, "error=access_denied");

        Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.Equal("/Account/Login", answer.Headers.Location!.ToString());
    }

    private static Task<int> CountLoginsAsync(TestApp app, string email) =>
        app.WithUsersAsync(async users => (await users.GetLoginsAsync((await users.FindByEmailAsync(email))!)).Count);
}
