using System.Net.Http.Json;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoFacImplementationWeb.Controllers;
using AutoFacImplementationWeb.Implementation;
using AutoFacImplementationWeb.Interface;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Test.AutoFacImplementationWeb;

public class AutofacContainerTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AutofacContainerTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void WhenApplicationStarts_ThenAutofacIsTheServiceProvider()
    {
        Assert.IsType<AutofacServiceProvider>(_factory.Services);
    }

    [Fact]
    public async Task WhenPersonListIsRequested_ThenConstructorInjectionReturnsNames()
    {
        var result = await _factory.CreateClient().GetFromJsonAsync<List<string>>("api/person/personList");

        Assert.Equal(["Code Maze", "John Doe"], result);
    }

    [Theory]
    [InlineData("api/StringHelper/getUpperCase/code maze")]
    [InlineData("api/RequiredStringHelper/getUpperCase/code maze")]
    public async Task WhenUpperCaseIsRequested_ThenPropertyInjectionReturnsUpperCaseName(string url)
    {
        var result = await _factory.CreateClient().GetStringAsync(url);

        Assert.Equal("CODE MAZE", result);
    }

    [Fact]
    public async Task WhenNamesArePosted_ThenFromBodyParameterIsFilled()
    {
        string[] names = ["Code Maze", "John Doe"];
        var response = await _factory.CreateClient().PostAsJsonAsync("api/person/countPersons", names);

        Assert.Equal(2, await response.Content.ReadFromJsonAsync<int>());
    }

    [Fact]
    public void GivenRequiredProperty_WhenNotAutowired_ThenAutofacStillInjectsIt()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<StringBusiness>().As<IStringBusiness>();
        builder.RegisterType<RequiredStringHelperController>();
        builder.RegisterType<StringHelperController>();
        using var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        Assert.NotNull(scope.Resolve<RequiredStringHelperController>().StringBusiness);
        Assert.Null(scope.Resolve<StringHelperController>().StringBusiness);
    }
}
