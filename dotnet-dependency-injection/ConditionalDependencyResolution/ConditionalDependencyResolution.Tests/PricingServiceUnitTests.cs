using ConditionalDependencyResolution.Pricing;

namespace ConditionalDependencyResolution.Tests;

public class PricingServiceUnitTests : BaseUnitTest
{
    [Fact]
    public void GivenStandardAndPremiumPricing_WhenUsingProxy_ThenPriceFollowsCustomer()
    {
        using var scope = _serviceProvider.CreateScope();

        var customer = scope.ServiceProvider.GetRequiredService<CustomerContext>();
        var pricingService = scope.ServiceProvider.GetRequiredService<IPricingService>();

        Assert.Equal(200m, pricingService.Calculate(100m, 2));

        customer.IsPremium = true;

        Assert.Equal(190m, pricingService.Calculate(100m, 2));
    }
}
