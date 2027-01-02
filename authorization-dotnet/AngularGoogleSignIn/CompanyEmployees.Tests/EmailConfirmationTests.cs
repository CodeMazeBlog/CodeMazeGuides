using System.Net;
using System.Net.Http.Json;

namespace CompanyEmployees.Tests;

public class EmailConfirmationTests
{
    [Fact]
    public async Task WhenUserRegisters_ThenEmailLinksToOurClient()
    {
        using var factory = new ApiFactory();

        await RegisterWithoutConfirmingAsync(factory);

        var message = Assert.Single(factory.Emails.Messages);
        Assert.Equal("Email Confirmation token", message.Subject);
        Assert.Contains("href=\"http://localhost:4200/authentication/emailconfirmation?token=", message.Content);
        Assert.DoesNotContain("evil", message.Content);
    }

    [Theory]
    [InlineData("Anna_Pass", "Email is not confirmed")]
    [InlineData("Wrong_Pass", "Invalid Authentication")]
    public async Task WhenEmailIsNotConfirmed_ThenOnlyTheRightPasswordShowsIt(string password, string expected)
    {
        using var factory = new ApiFactory();
        var client = await RegisterWithoutConfirmingAsync(factory);

        var response = await client.LoginAsync("anna@example.com", password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(expected, (await response.ReadAuthAsync()).ErrorMessage);
    }

    [Fact]
    public async Task WhenLinkOfTheEmailIsFollowed_ThenLoginWorks()
    {
        using var factory = new ApiFactory();
        var client = await RegisterWithoutConfirmingAsync(factory);

        var confirmation = await client.GetAsync($"api/accounts/emailconfirmation{factory.Emails.LastLink().Query}");
        var login = await client.LoginAsync("anna@example.com", "Anna_Pass");

        Assert.Equal(HttpStatusCode.OK, confirmation.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Theory]
    [InlineData("anna@example.com")]
    [InlineData("nobody@example.com")]
    public async Task WhenTokenOrUserIsWrong_ThenAnswerIsTheSame(string email)
    {
        using var factory = new ApiFactory();
        var client = await RegisterWithoutConfirmingAsync(factory);

        var response = await client.GetAsync($"api/accounts/emailconfirmation?email={email}&token=wrong-token");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Invalid Email Confirmation Request", await response.Content.ReadAsStringAsync());
    }

    private static async Task<HttpClient> RegisterWithoutConfirmingAsync(ApiFactory factory)
    {
        var client = factory.CreateClient();

        // an address in the request must not reach the email
        var response = await client.PostAsJsonAsync("api/accounts/registration", new
        {
            email = "anna@example.com",
            password = "Anna_Pass",
            confirmPassword = "Anna_Pass",
            clientURI = "https://evil.example.com/authentication/emailconfirmation"
        });

        response.EnsureSuccessStatusCode();

        return client;
    }
}
