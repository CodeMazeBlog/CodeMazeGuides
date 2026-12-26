using System.Globalization;
using BookStoreWithData.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MvcViewsAndLayouts.Tests;

// Runs the application with a SQLite database in memory instead of SQL Server.
public sealed class BookStoreFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // The pages format prices and dates with the culture of the server.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");

        _connection.Open();

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<BookStoreWithDataContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<BookStoreWithDataContext>>();
            services.AddDbContext<BookStoreWithDataContext>(options => options.UseSqlite(_connection));
        });
    }

    // Creates the tables from the model and inserts the seed data.
    public void CreateDatabase() => Execute(context => context.Database.EnsureCreated());

    public T Execute<T>(Func<BookStoreWithDataContext, T> query)
    {
        using var scope = Services.CreateScope();

        return query(scope.ServiceProvider.GetRequiredService<BookStoreWithDataContext>());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
