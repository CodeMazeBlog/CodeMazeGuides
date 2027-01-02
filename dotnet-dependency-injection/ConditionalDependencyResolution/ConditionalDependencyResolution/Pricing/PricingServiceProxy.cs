namespace ConditionalDependencyResolution.Pricing;

public class PricingServiceProxy : IPricingService
{
    private readonly StandardPricingService _standardService;
    private readonly PremiumPricingService _premiumService;
    private readonly CustomerContext _customer;

    public PricingServiceProxy(
        StandardPricingService standardService,
        PremiumPricingService premiumService,
        CustomerContext customer)
    {
        _standardService = standardService;
        _premiumService = premiumService;
        _customer = customer;
    }

    public decimal Calculate(decimal basePrice, int quantity)
    {
        IPricingService service = _customer.IsPremium ? _premiumService : _standardService;

        return service.Calculate(basePrice, quantity);
    }
}