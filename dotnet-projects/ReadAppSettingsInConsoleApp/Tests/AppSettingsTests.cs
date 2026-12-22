using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Tests;

public class AppSettingsTests
{
    private static IConfigurationRoot BuildConfiguration(string environment = "Production") =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
            .Build();

    [Fact]
    public void GivenAppSettingsJson_WhenReadingTopLevelKey_ThenReturnsValue()
    {
        var configuration = BuildConfiguration();

        Assert.Equal("Hello there", configuration["Settings1"]);
        Assert.Equal("Hello there", configuration.GetSection("Settings1").Value);
    }

    [Fact]
    public void GivenNestedSection_WhenReadingWithColonKeyOrSection_ThenReturnsValue()
    {
        var configuration = BuildConfiguration();

        Assert.Equal("Hello from nested configuration section!", configuration["AppSettings:Settings2"]);
        Assert.Equal("Hello from nested configuration section!", configuration.GetSection("AppSettings")["Settings2"]);
    }

    [Fact]
    public void GivenConnectionStringsSection_WhenCallingGetConnectionString_ThenReturnsConnectionString()
    {
        var configuration = BuildConfiguration();

        Assert.Equal(
            configuration["ConnectionStrings:DefaultConnection"],
            configuration.GetConnectionString("DefaultConnection"));
        Assert.StartsWith("Server=", configuration.GetConnectionString("DefaultConnection"));
    }

    [Fact]
    public void GivenAppSettingsSection_WhenBindingOrGetting_ThenPropertyIsSet()
    {
        var configuration = BuildConfiguration();

        var appSettings = new AppSettings();
        configuration.GetSection("AppSettings").Bind(appSettings);
        var boundSettings = configuration.GetSection("AppSettings").Get<AppSettings>();

        Assert.Equal("Hello from nested configuration section!", appSettings.Settings2);
        Assert.Equal("Hello from nested configuration section!", boundSettings?.Settings2);
    }

    [Fact]
    public void GivenDevelopmentEnvironment_WhenEnvironmentFileIsAdded_ThenItOverridesAppSettingsJson()
    {
        var configuration = BuildConfiguration("Development");

        Assert.Equal("Hello from appsettings.Development.json!", configuration["AppSettings:Settings2"]);
        Assert.Equal("Hello there", configuration["Settings1"]);
    }

    [Fact]
    public void GivenEnvironmentVariable_WhenAddedAfterJson_ThenItOverridesJsonValue()
    {
        const string prefix = "ReadAppSettingsTests_";
        const string variable = prefix + "AppSettings__Settings2";
        Environment.SetEnvironmentVariable(variable, "Hello from an environment variable!");
        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables(prefix)
                .Build();

            Assert.Equal("Hello from an environment variable!", configuration["AppSettings:Settings2"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
    }

    [Fact]
    public void GivenMissingRequiredFile_WhenBuilding_ThenThrowsFileNotFoundException()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("missing.json", optional: false);

        Assert.Throws<FileNotFoundException>(() => builder.Build());
    }

    [Fact]
    public void GivenHostWithBaseDirectoryContentRoot_WhenResolvingOptions_ThenReturnsBoundSettings()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = "Production"
        });
        builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

        using var host = builder.Build();
        var appSettings = host.Services.GetRequiredService<IOptions<AppSettings>>().Value;

        Assert.Equal("Hello from nested configuration section!", appSettings.Settings2);
    }
}
