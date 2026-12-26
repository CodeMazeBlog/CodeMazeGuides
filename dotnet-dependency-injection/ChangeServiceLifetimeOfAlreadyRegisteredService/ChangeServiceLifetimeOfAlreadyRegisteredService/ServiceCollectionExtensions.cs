using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ChangeServiceLifetimeOfAlreadyRegisteredService;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ReplaceWithSingleton<TService, TImplementation>(this IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
        => services.Replace(new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Singleton));

    public static IServiceCollection ReplaceWithSingleton<TImplementation>(this IServiceCollection services)
       where TImplementation : class
       => services.Replace(new ServiceDescriptor(typeof(TImplementation), typeof(TImplementation), ServiceLifetime.Singleton));

    public static IServiceCollection ReplaceWithScoped<TService, TImplementation>(this IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
        => services.Replace(new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Scoped));

    public static IServiceCollection ReplaceWithScoped<TImplementation>(this IServiceCollection services)
        where TImplementation : class
        => services.Replace(new ServiceDescriptor(typeof(TImplementation), typeof(TImplementation), ServiceLifetime.Scoped));

    public static IServiceCollection ReplaceWithTransient<TService, TImplementation>(this IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
        => services.Replace(new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Transient));

    public static IServiceCollection ReplaceWithTransient<TImplementation>(this IServiceCollection services)
        where TImplementation : class
        => services.Replace(new ServiceDescriptor(typeof(TImplementation), typeof(TImplementation), ServiceLifetime.Transient));

    public static IServiceCollection ChangeLifetime<TService>(this IServiceCollection services, ServiceLifetime lifetime)
        where TService : class
    {
        var current = services.Last(d => d.ServiceType == typeof(TService) && !d.IsKeyedService);

        var changed = current switch
        {
            { ImplementationType: { } type } => new ServiceDescriptor(typeof(TService), type, lifetime),
            { ImplementationFactory: { } factory } => new ServiceDescriptor(typeof(TService), factory, lifetime),
            _ => throw new InvalidOperationException("A registered instance is always a singleton.")
        };

        services[services.IndexOf(current)] = changed;

        return services;
    }
}
