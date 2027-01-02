using System.Net;
using System.Net.Http.Json;
using CompanyEmployees.Entities.DataTransferObjects;
using CompanyEmployees.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyEmployees.Tests;

public class RegistrationTests
{
    [Fact]
    public async Task WhenRegistrationIsValid_ThenUserIsStored()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/accounts/registration", AnnaWith("Anna_Pass1"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var scope = factory.Services.CreateScope();
        var user = scope.ServiceProvider.GetRequiredService<RepositoryContext>().Users.Single();
        Assert.Equal("anna@example.com", user.UserName);
        Assert.Equal("Anna", user.FirstName);
    }

    [Fact]
    public async Task WhenPasswordBreaksTheRules_ThenIdentityErrorsAreReturned()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/accounts/registration", AnnaWith("test"));
        var body = await response.Content.ReadFromJsonAsync<RegistrationResponseDto>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(body!.IsSuccessfulRegistration);
        Assert.Equal(
        [
            "Passwords must be at least 7 characters.",
            "Passwords must have at least one non alphanumeric character.",
            "Passwords must have at least one uppercase ('A'-'Z')."
        ], body.Errors);
    }

    [Fact]
    public async Task WhenEmailIsTaken_ThenRegistrationIsRefused()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("api/accounts/registration", AnnaWith("Anna_Pass"));

        var response = await client.PostAsJsonAsync("api/accounts/registration", AnnaWith("Other_Pass"));
        var body = await response.Content.ReadFromJsonAsync<RegistrationResponseDto>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
        [
            "Username 'anna@example.com' is already taken.",
            "Email 'anna@example.com' is already taken."
        ], body!.Errors);
    }

    [Fact]
    public async Task WhenModelIsInvalid_ThenValidationErrorsAreReturned()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/accounts/registration",
            new { password = "Anna_Pass1", confirmPassword = "Other_Pass1" });
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Email is required.", problem!.Errors["Email"].Single());
        Assert.Equal("The password and confirmation password do not match.",
            problem.Errors["ConfirmPassword"].Single());
    }

    private static object AnnaWith(string password) => new
    {
        firstName = "Anna",
        lastName = "Simmons",
        email = "anna@example.com",
        password,
        confirmPassword = password
    };
}
