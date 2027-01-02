using CompanyEmployees.Client.Services;
using CompanyEmployees.Controllers;
using CompanyEmployees.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

// The tests capture Console.Out and share the static HttpClient of each service.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace CompanyEmployees.Client.Tests;

/// <summary>
/// Starts the API in memory with a fresh database, and sends the requests of the
/// services to it. The services keep their private static HttpClient, so we only
/// replace the message handler inside of it.
/// </summary>
public sealed class InMemoryApi : IDisposable
{
    // Both projects have a Program class, so a controller names the API project here.
    private readonly WebApplicationFactory<CompaniesController> _factory =
        new WebApplicationFactory<CompaniesController>()
            // In Development, the developer exception page answers a canceled request
            // with a 499 response, and TestServer still hands it to the client.
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

    public InMemoryApi()
    {
        using var scope = _factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<RepositoryContext>().Database;
        database.EnsureDeleted();
        database.EnsureCreated();

        Handler(CrudClient(null)) = _factory.Server.CreateHandler();
        Handler(PatchClient(null)) = _factory.Server.CreateHandler();
        Handler(CancellationClient(null)) = _factory.Server.CreateHandler();
    }

    public HttpClient CreateClient() => _factory.CreateClient();

    public static async Task<string[]> CaptureOutput(Func<Task> action)
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            await action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }

    public void Dispose() => _factory.Dispose();

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_handler")]
    private static extern ref HttpMessageHandler Handler(HttpMessageInvoker client);

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_httpClient")]
    private static extern ref HttpClient CrudClient(HttpClientCrudService? service);

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_httpClient")]
    private static extern ref HttpClient PatchClient(HttpClientPatchService? service);

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_httpClient")]
    private static extern ref HttpClient CancellationClient(HttpClientCancellationService? service);
}
