using ConditionalDependencyResolution.Pricing;

namespace ConditionalDependencyResolution.Tests;

public class PricingRegistrationUnitTests
{
    [Fact]
    public void GivenConditionInRegistration_WhenCustomerChanges_ThenOnlyNewInstancesFollow()
    {
        var services = new ServiceCollection();

        services.AddScoped<CustomerContext>();
        services.AddTransient<StandardPricingService>();
        services.AddTransient<PremiumPricingService>();
        services.AddTransient<IPricingService>(sp =>
            sp.GetRequiredService<CustomerContext>().IsPremium
                ? sp.GetRequiredService<PremiumPricingService>()
                : sp.GetRequiredService<StandardPricingService>());

        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();

        var resolvedBefore = scope.ServiceProvider.GetRequiredService<IPricingService>();

        scope.ServiceProvider.GetRequiredService<CustomerContext>().IsPremium = true;

        var resolvedAfter = scope.ServiceProvider.GetRequiredService<IPricingService>();

        Assert.Equal(200m, resolvedBefore.Calculate(100m, 2));
        Assert.Equal(190m, resolvedAfter.Calculate(100m, 2));
    }
}
