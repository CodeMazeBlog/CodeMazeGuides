using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace CompanyEmployees.Tests;

public class RoleTests
{
    private const string RoleClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

    [Fact]
    public async Task WhenUserRegisters_ThenTokenHoldsTheViewerRole()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");

        var token = await GetTokenAsync(client);

        Assert.Equal("Viewer", new JwtSecurityTokenHandler().ReadJwtToken(token).Payload[RoleClaim]);
    }

    [Fact]
    public async Task WhenUserIsOnlyAViewer_ThenPrivacyIsForbidden()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        client.UseToken(await GetTokenAsync(client));

        var response = await client.GetAsync("api/companies/privacy");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task WhenUserIsAnAdministratorToo_ThenPrivacyShowsBothRoles()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        await factory.ChangeUserAsync("anna@example.com", (users, anna) => users.AddToRoleAsync(anna, "Administrator"));
        client.UseToken(await GetTokenAsync(client));

        var claims = await client.GetStringAsync("api/companies/privacy");

        Assert.Contains($$"""{"type":"{{RoleClaim}}","value":"Viewer"}""", claims);
        Assert.Contains($$"""{"type":"{{RoleClaim}}","value":"Administrator"}""", claims);
    }

    private static async Task<string?> GetTokenAsync(HttpClient client)
    {
        var login = await client.LoginAsync("anna@example.com", "Anna_Pass");

        return (await login.ReadAuthAsync()).Token;
    }
}
