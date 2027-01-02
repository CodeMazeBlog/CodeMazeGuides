using System.Net;
using System.Net.Http.Json;
using CompanyEmployees.Repository;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyEmployees.Tests;

public class ExternalLoginTests
{
    private const string AccountExists = "An account with this email already exists. Log in with your password.";

    [Fact]
    public async Task WhenUserIsNew_ThenAccountWithConfirmedEmailIsStored()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        factory.Google.Payload = GoogleAccount("mark@example.com");

        var first = await ExternalLoginAsync(client);
        var second = await ExternalLoginAsync(client);

        Assert.NotNull((await first.ReadAuthAsync()).Token);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var login = Assert.Single(GetLogins(factory));
        Assert.Equal(("GOOGLE", "google-1"), (login.LoginProvider, login.ProviderKey));
        await factory.ChangeUserAsync("mark@example.com", async (users, mark) =>
        {
            Assert.True(mark.EmailConfirmed);
            Assert.True(await users.IsInRoleAsync(mark, "Viewer"));
        });
    }

    [Fact]
    public async Task WhenTokenIsInvalid_ThenLoginIsRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await ExternalLoginAsync(client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Invalid External Authentication.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task WhenGoogleDidNotVerifyTheEmail_ThenLoginIsRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        factory.Google.Payload = GoogleAccount("anna@example.com", emailVerified: false);

        var response = await ExternalLoginAsync(client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(GetLogins(factory));
    }

    [Fact]
    public async Task WhenProviderIsNotGoogle_ThenLoginIsRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        factory.Google.Payload = GoogleAccount("mark@example.com");

        var response = await ExternalLoginAsync(client, "ANYTHING");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(GetLogins(factory));
    }

    [Fact]
    public async Task WhenGoogleHostsTheAddress_ThenConfirmedAccountIsLinked()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        factory.Google.Payload = GoogleAccount("anna@example.com", hostedDomain: "example.com");

        var response = await ExternalLoginAsync(client);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(GetLogins(factory));
    }

    [Fact]
    public async Task WhenGoogleDoesNotHostTheAddress_ThenAccountIsNotLinked()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        factory.Google.Payload = GoogleAccount("anna@example.com");

        var response = await ExternalLoginAsync(client);

        Assert.Equal(AccountExists, await response.Content.ReadAsStringAsync());
        Assert.Empty(GetLogins(factory));
    }

    [Fact]
    public async Task WhenAccountWasNeverConfirmed_ThenItIsNotLinked()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        // somebody else has registered Anna's address with a password of their own
        await client.PostAsJsonAsync("api/accounts/registration",
            new { email = "anna@example.com", password = "Other_Pass", confirmPassword = "Other_Pass" });
        factory.Google.Payload = GoogleAccount("anna@example.com", hostedDomain: "example.com");

        var response = await ExternalLoginAsync(client);

        Assert.Equal(AccountExists, await response.Content.ReadAsStringAsync());
        Assert.Empty(GetLogins(factory));
    }

    [Fact]
    public async Task WhenAccountCannotBeStored_ThenLoginIsRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        // the default user name rules don't allow an apostrophe
        factory.Google.Payload = GoogleAccount("o'neil@example.com");

        var response = await ExternalLoginAsync(client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task WhenAccountIsLocked_ThenGoogleLoginIsRefusedToo()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        factory.Google.Payload = GoogleAccount("mark@example.com");
        await ExternalLoginAsync(client);
        await factory.ChangeUserAsync("mark@example.com",
            (users, mark) => users.SetLockoutEndDateAsync(mark, DateTimeOffset.UtcNow.AddMinutes(2)));

        var response = await ExternalLoginAsync(client);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("The account is locked out", (await response.ReadAuthAsync()).ErrorMessage);
    }

    [Fact]
    public async Task WhenTwoStepIsOn_ThenGoogleLoginAsksForTheCodeToo()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        factory.Google.Payload = GoogleAccount("mark@example.com");
        await ExternalLoginAsync(client);
        await factory.ChangeUserAsync("mark@example.com", (users, mark) => users.SetTwoFactorEnabledAsync(mark, true));

        var login = await (await ExternalLoginAsync(client)).ReadAuthAsync();

        Assert.True(login.Is2StepVerificationRequired);
        Assert.Null(login.Token);
        Assert.NotNull(login.LoginToken);
    }

    private static GoogleJsonWebSignature.Payload GoogleAccount(string email, bool emailVerified = true,
        string? hostedDomain = null) =>
        new() { Subject = "google-1", Email = email, EmailVerified = emailVerified, HostedDomain = hostedDomain };

    private static Task<HttpResponseMessage> ExternalLoginAsync(HttpClient client, string provider = "GOOGLE") =>
        client.PostAsJsonAsync("api/accounts/externallogin", new { provider, idToken = "the ID token from Google" });

    private static List<IdentityUserLogin<string>> GetLogins(ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        return scope.ServiceProvider.GetRequiredService<RepositoryContext>().UserLogins.ToList();
    }
}
