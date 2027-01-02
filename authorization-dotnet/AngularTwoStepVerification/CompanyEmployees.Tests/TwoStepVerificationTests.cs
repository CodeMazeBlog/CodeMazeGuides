using System.Net;
using System.Net.Http.Json;
using CompanyEmployees.Entities.DataTransferObjects;

namespace CompanyEmployees.Tests;

public class TwoStepVerificationTests
{
    [Fact]
    public async Task WhenTwoStepIsOn_ThenLoginSendsCodeInPlaceOfTheToken()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var login = await LoginWithTwoStepAsync(factory, client);

        Assert.True(login.Is2StepVerificationRequired);
        Assert.False(login.IsAuthSuccessful);
        Assert.Null(login.Token);
        Assert.Equal("Email", login.Provider);
        var email = Assert.Single(factory.Emails.Messages);
        Assert.Equal("Authentication token", email.Subject);
        Assert.Matches("^[0-9]{6}$", email.Content);
    }

    [Fact]
    public async Task WhenCodeAndLoginTokenAreRight_ThenTokenOpensCompanies()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var login = await LoginWithTwoStepAsync(factory, client);

        var response = await VerifyAsync(client, factory.Emails.Messages.Single().Content, login.LoginToken);
        client.UseToken((await response.ReadAuthAsync()).Token);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("api/companies")).StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("wrong-login-token")]
    public async Task WhenPasswordWasNotEntered_ThenRightCodeIsRefused(string? loginToken)
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await RegisterWithTwoStepAsync(factory);

        // a code that is right at this moment, although nobody has asked for one
        var code = "";
        await factory.ChangeUserAsync("anna@example.com",
            async (users, anna) => code = await users.GenerateTwoFactorTokenAsync(anna, "Email"));

        var response = await VerifyAsync(client, code, loginToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task WhenCodeIsWrongThreeTimes_ThenAccountIsLocked()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var login = await LoginWithTwoStepAsync(factory, client);

        var first = await VerifyAsync(client, "wrong", login.LoginToken);
        var second = await VerifyAsync(client, "wrong", login.LoginToken);
        // the right password in between doesn't set the counter back
        var again = await (await client.LoginAsync("anna@example.com", "Anna_Pass")).ReadAuthAsync();
        var third = await VerifyAsync(client, "wrong", again.LoginToken);
        var code = factory.Emails.Messages[1].Content;
        var rightCode = await VerifyAsync(client, code, again.LoginToken);

        Assert.Equal("Invalid Token Verification", await first.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Equal("The account is locked out", (await third.ReadAuthAsync()).ErrorMessage);
        Assert.Equal("Locked out account information", factory.Emails.Messages.Last().Subject);
        Assert.Equal(HttpStatusCode.Unauthorized, rightCode.StatusCode);
    }

    [Theory]
    [InlineData("Phone")]
    [InlineData("Unknown")]
    public async Task WhenProviderIsNotValidForTheUser_ThenItIsRefused(string provider)
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var login = await LoginWithTwoStepAsync(factory, client);

        var response = await VerifyAsync(client, "123456", login.LoginToken, provider);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task RegisterWithTwoStepAsync(ApiFactory factory)
    {
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        await factory.ChangeUserAsync("anna@example.com", (users, anna) => users.SetTwoFactorEnabledAsync(anna, true));
    }

    private static async Task<AuthResponseDto> LoginWithTwoStepAsync(ApiFactory factory, HttpClient client)
    {
        await RegisterWithTwoStepAsync(factory);
        var response = await client.LoginAsync("anna@example.com", "Anna_Pass");

        return await response.ReadAuthAsync();
    }

    private static Task<HttpResponseMessage> VerifyAsync(HttpClient client, string code, string? loginToken,
        string provider = "Email") =>
        client.PostAsJsonAsync("api/accounts/twostepverification",
            new { email = "anna@example.com", provider, token = code, loginToken });
}
