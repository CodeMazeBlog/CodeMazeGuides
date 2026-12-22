using Microsoft.Extensions.Configuration;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

var builder = new ConfigurationBuilder();
builder.SetBasePath(AppContext.BaseDirectory)
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
       .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
       .AddEnvironmentVariables();

IConfigurationRoot configuration = builder.Build();

var example1 = configuration["Settings1"];
Console.WriteLine(example1);

var example1UsingSection = configuration.GetSection("Settings1");
Console.WriteLine(example1UsingSection.Value);

var settings = configuration["AppSettings:Settings2"];
Console.WriteLine(settings);

var settings2 = configuration.GetSection("AppSettings");
Console.WriteLine(settings2["Settings2"]);

var connectionString = configuration.GetConnectionString("DefaultConnection");
Console.WriteLine(connectionString);

var appSettings = new AppSettings();
configuration.GetSection("AppSettings").Bind(appSettings);
Console.WriteLine(appSettings.Settings2);

var boundSettings = configuration.GetSection("AppSettings").Get<AppSettings>();
Console.WriteLine(boundSettings?.Settings2);
