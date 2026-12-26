using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CompanyEmployees.Tests;

public class AuthenticationTests
{
    [Fact]
    public async Task WhenNoTokenIsSent_ThenCompaniesAreRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("api/companies");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("anna@example.com", "Wrong_Pass")]
    [InlineData("nobody@example.com", "Anna_Pass")]
    public async Task WhenPasswordOrUserIsWrong_ThenAnswerIsTheSame(string email, string password)
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        var response = await client.LoginAsync(email, password);
        var body = await response.ReadAuthAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Invalid Authentication", body.ErrorMessage);
        Assert.Null(body.Token);
    }

    // The token lives for five minutes, and the API allows five more for clocks that differ.
    [Theory]
    [InlineData(-4, HttpStatusCode.OK)]
    [InlineData(-6, HttpStatusCode.Unauthorized)]
    public async Task WhenTokenHasExpired_ThenItIsRefusedFiveMinutesLater(int expiryInMinutes, HttpStatusCode expected)
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        client.UseToken(CreateToken(expiryInMinutes));

        var response = await client.GetAsync("api/companies");

        Assert.Equal(expected, response.StatusCode);
    }

    private static string CreateToken(int expiryInMinutes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ApiFactory.SecurityKey));

        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: "CodeMazeAPI",
            audience: "https://localhost:5001",
            expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)));
    }
}
