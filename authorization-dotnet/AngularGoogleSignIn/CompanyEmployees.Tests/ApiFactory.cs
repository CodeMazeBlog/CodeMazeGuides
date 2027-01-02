using System.Net.Http.Json;
using CompanyEmployees.Entities.Models;
using CompanyEmployees.JwtFeatures;
using CompanyEmployees.Repository;
using EmailService;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CompanyEmployees.Tests;

// Runs the API in memory, with an SQLite database in memory in place of SQL Server.
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string SecurityKey = "a-made-up-key-that-only-the-tests-use";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public RecordingEmailSender Emails { get; } = new();

    public TestClock Clock { get; } = new();

    public FakeGoogle Google { get; } = new();

    public ApiFactory()
    {
        ClientOptions.BaseAddress = new Uri("https://localhost:5001");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.UseSetting("JwtSettings:securityKey", SecurityKey);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<RepositoryContext>>();
            services.RemoveAll<DbContextOptions<RepositoryContext>>();
            services.AddDbContext<RepositoryContext>(options => options.UseSqlite(_connection));

            services.AddSingleton<IEmailSender>(Emails);
            services.AddSingleton<TimeProvider>(Clock);
            services.AddSingleton(Google);
            services.AddScoped<JwtHandler, FakeGoogleJwtHandler>();
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<RepositoryContext>().Database.EnsureCreated();

        return host;
    }

    public async Task RegisterAsync(string email, string password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/accounts/registration",
            new { firstName = "Anna", lastName = "Simmons", email, password, confirmPassword = password });

        response.EnsureSuccessStatusCode();

        // the user clicks the link in the email
        var confirmation = await client.GetAsync($"api/accounts/emailconfirmation{Emails.LastLink().Query}");

        confirmation.EnsureSuccessStatusCode();
        Emails.Messages.Clear();
    }

    public async Task ChangeUserAsync(string email, Func<UserManager<User>, User, Task> change)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        await change(userManager, (await userManager.FindByEmailAsync(email))!);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
