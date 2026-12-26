using IdentityByExamples.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityByExamples;

public static class SeedUser
{
    // Adds one account with a password, so we can try the login of an existing user.
    public static async Task AddAsync(WebApplication app)
    {
        var section = app.Configuration.GetSection("SeedUser");
        if (section["Email"] is not { } email || section["Password"] is not { } password)
            return;

        using var scope = app.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        var result = await userManager.CreateAsync(
            new User { UserName = email, Email = email, EmailConfirmed = true }, password);
        if (!result.Succeeded)
            app.Logger.LogWarning("The seed user was not created: {Errors}", result);
    }
}
