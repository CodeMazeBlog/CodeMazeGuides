using CompanyEmployees.Client.Services;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

ConfigureServices(services);

using var provider = services.BuildServiceProvider();

try
{
    await provider.GetRequiredService<IHttpClientServiceImplementation>()
        .Execute();
}
catch (Exception ex)
{
    Console.WriteLine($"Something went wrong: {ex}");
}

static void ConfigureServices(IServiceCollection services)
{
    services.AddScoped<IHttpClientServiceImplementation, HttpClientCrudService>();
    //services.AddScoped<IHttpClientServiceImplementation, HttpClientPatchService>();
    //services.AddScoped<IHttpClientServiceImplementation, HttpClientCancellationService>();
}
