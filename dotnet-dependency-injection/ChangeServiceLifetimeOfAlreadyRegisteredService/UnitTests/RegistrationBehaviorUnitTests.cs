using ChangeServiceLifetimeOfAlreadyRegisteredService;
using ChangeServiceLifetimeOfAlreadyRegisteredService.Services;
using Microsoft.Extensions.DependencyInjection;

namespace UnitTests;

public class RegistrationBehaviorUnitTests
{
    [Fact]
    public void GivenNoRegistration_WhenReplaceWithSingleton_ThenServiceIsAdded()
    {
        var services = new ServiceCollection();

        services.ReplaceWithSingleton<IService, DefaultService>();

        Assert.Single(services);
    }

    [Fact]
    public void GivenTwoRegistrations_WhenReplaceWithSingleton_ThenFirstIsRemovedAndNewOneIsLast()
    {
        var services = new ServiceCollection();
        services.AddScoped<IService, DefaultService>();
        services.AddScoped<IService, LocalDevelopmentService>();

        services.ReplaceWithSingleton<IService, DefaultService>();

        Assert.Equal(2, services.Count);
        Assert.Equal(typeof(LocalDevelopmentService), services[0].ImplementationType);
        Assert.Equal(typeof(DefaultService), services[1].ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, services[1].Lifetime);
    }

    [Fact]
    public void GivenTypeRegistration_WhenChangeLifetime_ThenImplementationTypeIsKept()
    {
        var services = new ServiceCollection();
        services.AddScoped<IService, DefaultService>();

        services.ChangeLifetime<IService>(ServiceLifetime.Singleton);

        var descriptor = Assert.Single(services);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
        Assert.Equal(typeof(DefaultService), descriptor.ImplementationType);
    }

    [Fact]
    public void GivenFactoryRegistration_WhenChangeLifetime_ThenFactoryIsKept()
    {
        Func<IServiceProvider, IService> factory = _ => new FakeService();
        var services = new ServiceCollection();
        services.AddScoped(factory);

        services.ChangeLifetime<IService>(ServiceLifetime.Transient);

        var descriptor = Assert.Single(services);
        Assert.Equal(ServiceLifetime.Transient, descriptor.Lifetime);
        Assert.Same(factory, descriptor.ImplementationFactory);
    }

    [Fact]
    public void GivenTwoRegistrations_WhenChangeLifetime_ThenLastOneChangesAndOrderIsKept()
    {
        var services = new ServiceCollection();
        services.AddScoped<IService, DefaultService>();
        services.AddScoped<IService, LocalDevelopmentService>();

        services.ChangeLifetime<IService>(ServiceLifetime.Singleton);

        Assert.Equal(typeof(DefaultService), services[0].ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, services[0].Lifetime);
        Assert.Equal(typeof(LocalDevelopmentService), services[1].ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, services[1].Lifetime);
    }

    [Fact]
    public void GivenInstanceRegistration_WhenChangeLifetime_ThenThrows()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IService>(new FakeService());

        Assert.Throws<InvalidOperationException>(() => services.ChangeLifetime<IService>(ServiceLifetime.Scoped));
    }

    [Fact]
    public void GivenNoRegistration_WhenChangeLifetime_ThenThrows()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => services.ChangeLifetime<IService>(ServiceLifetime.Scoped));
    }
}

public class FakeService : IService
{
}
