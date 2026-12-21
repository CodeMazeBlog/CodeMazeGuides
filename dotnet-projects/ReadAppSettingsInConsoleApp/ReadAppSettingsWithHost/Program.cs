using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

using var host = builder.Build();

var appSettings = host.Services.GetRequiredService<IOptions<AppSettings>>().Value;
Console.WriteLine(appSettings.Settings2);
Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));
