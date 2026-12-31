namespace ResolveIoptionsInsideProgramCs;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using ResolveIoptionsInsideProgramCs.DTOs;
using ResolveIoptionsInsideProgramCs.Extensions;
using System.Net.Http.Json;

public class ResolveIoptionsInsideProgramCsTests
{
    [Fact]
    public void WhenGetSettingsIncorrect_ThenSettingsAreResolved()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions() { });

        // Act
        var mySettingsWrapped = builder.GetSettingsIncorrect();

        // Assert
        Assert.NotNull(mySettingsWrapped);
        Assert.NotNull(mySettingsWrapped.Value);
        Assert.False(string.IsNullOrWhiteSpace(mySettingsWrapped.Value.ImportantSetting));
    }

    [Fact]
    public void WhenGetSpecificValue_TheTheValueShouldBeReturned()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions() { });

        // Act
        var mySettings = builder.GetSpecificValue();

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(mySettings));
    }

    [Fact]
    public void WhenBindToSettingsModel_ThenSettingsAreBoundToModel()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions() { });

        // Act
        var mySettings = builder.BindToSettingsModel();

        // Assert
        Assert.NotNull(mySettings);
        Assert.False(string.IsNullOrWhiteSpace(mySettings.ImportantSetting));
    }

    [Fact]
    public void WhenBindToSettingsModelAndWrapInIoptions_ThenSettingsAreWrappedInIoptions()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions() { });

        // Act
        var mySettingsWrapped = builder.BindToSettingsModelAndWrapInIoptions();

        // Assert
        Assert.NotNull(mySettingsWrapped);
        Assert.NotNull(mySettingsWrapped.Value);
        Assert.False(string.IsNullOrWhiteSpace(mySettingsWrapped.Value.ImportantSetting));
    }

    [Fact]
    public async Task WhenGetSettingsAfterBuild_ThenRegisteredSettingsAreResolved()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions() { });
        builder.Services.Configure<MySettings>(builder.Configuration.GetSection("MySettings"));
        await using var app = builder.Build();

        // Act
        var resolvedOptions = app.GetSettingsAfterBuild();

        // Assert
        Assert.Equal("ImportantSettingValue", resolvedOptions.Value.ImportantSetting);
    }

    [Fact]
    public async Task WhenRegisterAndResolveOptionsThroughServiceImplementationFactoryDelegate_ThenSettingsAreRetrieved()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        var tenant = "tenantA";
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("tenant", tenant);

        // Act
        var response = await client.GetFromJsonAsync<SettingsDto>("/api/business/get-settings");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(tenant, response.Tenant);
        Assert.False(string.IsNullOrWhiteSpace(response.MySettingsValue));
    }
}
