extern alias StartupClass;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace Tests;

public class StartupConfigurationTests
{
    [Theory]
    [InlineData("Development", "http://localhost:5200/")]
    [InlineData("Production", "https://weather.example.com/")]
    public void GivenAnEnvironment_WhenProgramStarts_ThenItReadsTheMatchingBaseUrl(string environment, string expected)
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment(environment));

        using var client = CreateWeatherClient(factory.Services);

        Assert.Equal(expected, client.BaseAddress!.ToString());
        Assert.Equal(TimeSpan.FromSeconds(10), client.Timeout);
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task GivenAnEnvironment_WhenWeCallTheEndpoint_ThenOnlyDevelopmentHasIt(string environment, HttpStatusCode expected)
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment(environment));

        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/weather-api");

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public void GivenNoSettingsFile_WhenProgramStarts_ThenItThrowsOurMessage()
    {
        var emptyFolder = Directory.CreateTempSubdirectory();

        try
        {
            using var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder => builder.UseContentRoot(emptyFolder.FullName));

            var exception = Assert.Throws<InvalidOperationException>(() => factory.Services);

            Assert.Equal("The setting 'WeatherApi:BaseUrl' is missing.", exception.Message);
        }
        finally
        {
            emptyFolder.Delete();
        }
    }

    [Fact]
    public void GivenAnInvalidTimeout_WhenProgramStarts_ThenItThrows()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("WeatherApi:TimeoutInSeconds", "ten"));

        Assert.Throws<InvalidOperationException>(() => factory.Services);
    }

    [Fact]
    public void GivenUseSetting_WhenProgramReadsBeforeBuild_ThenItSeesTheNewValue()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("WeatherApi:BaseUrl", "https://test.example.com/"));

        using var client = CreateWeatherClient(factory.Services);

        Assert.Equal("https://test.example.com/", client.BaseAddress!.ToString());
    }

    [Fact]
    public void GivenConfigureAppConfiguration_WhenProgramReadsBeforeBuild_ThenItMissesTheNewValue()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder
                .UseEnvironment("Production")
                .ConfigureAppConfiguration(configuration => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?> { ["WeatherApi:BaseUrl"] = "https://test.example.com/" })));

        using var client = CreateWeatherClient(factory.Services);
        var configuration = factory.Services.GetRequiredService<IConfiguration>();

        Assert.Equal("https://weather.example.com/", client.BaseAddress!.ToString());
        Assert.Equal("https://test.example.com/", configuration["WeatherApi:BaseUrl"]);
    }

    [Fact]
    public void GivenConfigureWebApplicationBuilder_WhenProgramReadsBeforeBuild_ThenItSeesTheNewValue()
    {
        using var factory = new EarlySettingsFactory();

        using var client = CreateWeatherClient(factory.Services);

        Assert.Equal("https://test.example.com/", client.BaseAddress!.ToString());
    }

    [Theory]
    [InlineData("Development", "http://localhost:5200/")]
    [InlineData("Production", "https://weather.example.com/")]
    public void GivenAStartupClass_WhenItStarts_ThenItReadsTheMatchingBaseUrl(string environment, string expected)
    {
        using var factory = new WebApplicationFactory<StartupClass::StartupClassConfiguration.Startup>()
            .WithWebHostBuilder(builder => builder.UseEnvironment(environment));

        using var client = CreateWeatherClient(factory.Services);

        Assert.Equal(expected, client.BaseAddress!.ToString());
    }

    [Fact]
    public void GivenASection_WhenBoundToAClass_ThenBothValuesAreRead()
    {
        var weatherApi = BuildConfiguration(("WeatherApi:BaseUrl", "https://test.example.com/"), ("WeatherApi:TimeoutInSeconds", "5"))
            .GetSection("WeatherApi")
            .Get<WeatherApiSettings>();

        Assert.NotNull(weatherApi);
        Assert.Equal("https://test.example.com/", weatherApi.BaseUrl);
        Assert.Equal(5, weatherApi.TimeoutInSeconds);
    }

    [Fact]
    public void GivenASectionWithAMissingKey_WhenBoundToAClass_ThenThePropertyKeepsItsDefault()
    {
        var weatherApi = BuildConfiguration(("WeatherApi:BaseUrl", "https://test.example.com/"))
            .GetSection("WeatherApi")
            .Get<WeatherApiSettings>();

        Assert.NotNull(weatherApi);
        Assert.Equal(30, weatherApi.TimeoutInSeconds);
    }

    [Fact]
    public void GivenAMissingKey_WhenWeReadIt_ThenEachCallAnswersInItsOwnWay()
    {
        IConfiguration configuration = BuildConfiguration();

        Assert.Null(configuration["WeatherApi:BaseUrl"]);
        Assert.Equal(0, configuration.GetValue<int>("WeatherApi:TimeoutInSeconds"));
        Assert.Equal(30, configuration.GetValue("WeatherApi:TimeoutInSeconds", 30));
        Assert.Null(configuration.GetConnectionString("Default"));
        Assert.Null(configuration.GetSection("WeatherApi").Get<WeatherApiSettings>());
        Assert.Throws<InvalidOperationException>(() => configuration.GetRequiredSection("WeatherApi"));
    }

    private static HttpClient CreateWeatherClient(IServiceProvider services) =>
        services.GetRequiredService<IHttpClientFactory>().CreateClient("WeatherApi");

    private static IConfigurationRoot BuildConfiguration(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(value => KeyValuePair.Create(value.Key, (string?)value.Value)))
            .Build();

    private class EarlySettingsFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebApplicationBuilder(IHostApplicationBuilder hostApplicationBuilder)
        {
            hostApplicationBuilder.Configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["WeatherApi:BaseUrl"] = "https://test.example.com/" });

            base.ConfigureWebApplicationBuilder(hostApplicationBuilder);
        }
    }
}
