using Autofac;
using Autofac.Extras.Moq;
using DependencyInjectionWithConstructorParameters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Tests;

[TestClass]
public class DependencyInjectionWithConstructorParametersUnitTests
{
    [TestMethod]
    public void GivenDIAnimalSounds_ThenAnimalSoundsInjected()
    {
        string dogSound = "woof",
            catSound = "meow",
            cowSound = "moo",
            sheepSound = "baa";

        using var mock = AutoMock.GetLoose(cfg => cfg.RegisterInstance(sheepSound));

        mock.Mock<IDogSoundService>().Setup(x => x.GetSound()).Returns(dogSound);
        mock.Mock<IConfiguration>().Setup(x => x["CatSound"]).Returns(catSound);
        mock.Mock<IOptions<CowOptions>>().Setup(x => x.Value).Returns(new CowOptions()
        {
            CowSound = cowSound
        });

        var service = mock.Create<AnimalSoundService>();

        var expectedAnimalSounds = new string[] { dogSound, catSound, cowSound, sheepSound };
        CollectionAssert.AreEquivalent(expectedAnimalSounds, service.AnimalSounds);
    }

    [TestMethod]
    public void GivenActivatorUtilities_WhenServiceResolved_ThenSheepSoundPassedAlongside()
    {
        var services = CreateServicesWithoutAnimalSoundService();
        services.AddScoped<IAnimalSoundService>(serviceProvider =>
            ActivatorUtilities.CreateInstance<AnimalSoundService>(serviceProvider, "Baa"));

        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var service = (AnimalSoundService)scope.ServiceProvider.GetRequiredService<IAnimalSoundService>();

        CollectionAssert.AreEqual(new[] { "Woof", "Meow", "Moo", "Baa" }, service.AnimalSounds);
    }

    [TestMethod]
    public void GivenUnregisteredStringParameter_WhenServiceResolved_ThenThrows()
    {
        var services = CreateServicesWithoutAnimalSoundService();
        services.AddScoped<IAnimalSoundService, AnimalSoundService>();

        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();

        Assert.ThrowsExactly<InvalidOperationException>(
            () => scope.ServiceProvider.GetRequiredService<IAnimalSoundService>());
    }

    private static ServiceCollection CreateServicesWithoutAnimalSoundService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["CatSound"] = "Meow",
                ["CowSettings:CowSound"] = "Moo"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<CowOptions>(configuration.GetSection("CowSettings"));
        services.AddScoped<IDogSoundService, DogSoundService>();

        return services;
    }
}