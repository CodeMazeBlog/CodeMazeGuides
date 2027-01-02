using System.Net.Http.Json;
using CompanyEmployees.Entities.DataTransferObjects;

namespace CompanyEmployees.Tests;

public class CompaniesTests
{
    [Fact]
    public async Task WhenTokenOfTheLoginIsSent_ThenBothCompaniesComeWithTheFullAddress()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await factory.RegisterAsync("anna@example.com", "Anna_Pass");
        var login = await client.LoginAsync("anna@example.com", "Anna_Pass");
        client.UseToken((await login.ReadAuthAsync()).Token);

        var companies = await client.GetFromJsonAsync<List<CompanyDto>>("api/companies");

        Assert.Equal(["Admin_Solutions Ltd", "IT_Solutions Ltd"], companies!.Select(c => c.Name));
        Assert.Equal("312 Forest Avenue, BF 923 USA", companies![0].FullAddress);
    }
}
