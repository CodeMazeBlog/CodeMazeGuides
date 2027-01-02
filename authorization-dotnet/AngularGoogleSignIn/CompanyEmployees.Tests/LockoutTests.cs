using System.Net;
using System.Net.Http.Json;

namespace CompanyEmployees.Tests;

public class LockoutTests
{
    [Fact]
    public async Task WhenPasswordIsWrongThreeTimes_ThenAccountIsLockedAndOneEmailIsSent()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        var messages = new List<string?>();
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            // an address in the request must not reach the email
            var response = await client.PostAsJsonAsync("api/accounts/login",
                new { email = "anna@example.com", password = "Wrong_Pass", clientURI = "https://evil.example.com" });
            messages.Add((await response.ReadAuthAsync()).ErrorMessage);
        }

        Assert.Equal(
        [
            "Invalid Authentication",
            "Invalid Authentication",
            "The account is locked out",
            "The account is locked out",
            "The account is locked out"
        ], messages);
        var email = Assert.Single(factory.Emails.Messages);
        Assert.Equal("Locked out account information", email.Subject);
        Assert.Contains("href=\"http://localhost:4200/authentication/forgotpassword\"", email.Content);
    }

    [Fact]
    public async Task WhenAccountIsLocked_ThenRightPasswordWorksOnlyAfterTwoMinutes()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await LockAnnaAsync(factory, client);

        var during = await client.LoginAsync("anna@example.com", "Anna_Pass");
        factory.Clock.Offset = TimeSpan.FromMinutes(2.1);
        var afterwards = await client.LoginAsync("anna@example.com", "Anna_Pass");

        Assert.Equal(HttpStatusCode.Unauthorized, during.StatusCode);
        Assert.Equal("The account is locked out", (await during.ReadAuthAsync()).ErrorMessage);
        Assert.Equal(HttpStatusCode.OK, afterwards.StatusCode);
    }

    [Fact]
    public async Task WhenLoginSucceeds_ThenFailedAttemptsAreCountedFromZero()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        foreach (var password in new[] { "Wrong_Pass", "Wrong_Pass", "Anna_Pass", "Wrong_Pass", "Wrong_Pass" })
            await client.LoginAsync("anna@example.com", password);

        var response = await client.LoginAsync("anna@example.com", "Anna_Pass");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WhenPasswordIsReset_ThenLockoutEnds()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await LockAnnaAsync(factory, client);

        await client.PostAsJsonAsync("api/accounts/forgotpassword", new { email = "anna@example.com" });
        await client.PostAsJsonAsync("api/accounts/resetpassword", new
        {
            password = "New_Pass",
            confirmPassword = "New_Pass",
            email = "anna@example.com",
            token = factory.Emails.LastToken()
        });
        var response = await client.LoginAsync("anna@example.com", "New_Pass");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task LockAnnaAsync(ApiFactory factory, HttpClient client)
    {
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        for (var attempt = 1; attempt <= 3; attempt++)
            await client.LoginAsync("anna@example.com", "Wrong_Pass");
    }
}
