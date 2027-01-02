using System.Net;
using System.Net.Http.Json;

namespace CompanyEmployees.Tests;

public class PasswordResetTests
{
    [Fact]
    public async Task WhenUserIsKnown_ThenEmailLinksToOurClient()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        // an address in the request must not reach the email
        var response = await client.PostAsJsonAsync("api/accounts/forgotpassword",
            new { email = "anna@example.com", clientURI = "https://evil.example.com/authentication/resetpassword" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var message = Assert.Single(factory.Emails.Messages);
        Assert.Equal("Reset password token", message.Subject);
        Assert.Contains("href=\"http://localhost:4200/authentication/resetpassword?token=", message.Content);
        Assert.DoesNotContain("evil", message.Content);
    }

    [Fact]
    public async Task WhenUserIsUnknown_ThenAnswerIsTheSameAndNoEmailIsSent()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/accounts/forgotpassword",
            new { email = "nobody@example.com", clientURI = "http://localhost:4200" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(factory.Emails.Messages);
    }

    [Fact]
    public async Task WhenPasswordIsReset_ThenOnlyTheNewOneWorksAndTheLinkIsUsedUp()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var token = await RequestTokenAsync(factory, client);

        var first = await ResetAsync(client, "anna@example.com", token, "New_Pass");
        var second = await ResetAsync(client, "anna@example.com", token, "Third_Pass");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.LoginAsync("anna@example.com", "New_Pass")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync("anna@example.com", "Anna_Pass")).StatusCode);
    }

    [Theory]
    [InlineData("anna@example.com")]
    [InlineData("nobody@example.com")]
    public async Task WhenTokenOrUserIsWrong_ThenAnswerIsTheSame(string email)
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        var response = await ResetAsync(client, email, "wrong-token", "New_Pass");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("""{"errors":["Invalid token."]}""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task WhenEmailIsMissing_ThenModelErrorIsReturned()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/accounts/resetpassword",
            new { password = "New_Pass", confirmPassword = "New_Pass", token = "wrong-token" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<string> RequestTokenAsync(ApiFactory factory, HttpClient client)
    {
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        await client.PostAsJsonAsync("api/accounts/forgotpassword",
            new { email = "anna@example.com", clientURI = "http://localhost:4200" });

        return factory.Emails.LastToken();
    }

    private static Task<HttpResponseMessage> ResetAsync(HttpClient client, string email, string token, string password) =>
        client.PostAsJsonAsync("api/accounts/resetpassword",
            new { password, confirmPassword = password, email, token });
}
