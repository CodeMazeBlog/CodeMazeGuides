using ConditionalDependencyResolution.Alert;

namespace ConditionalDependencyResolution.Tests;

public class AlertServiceUnitTests : BaseUnitTest
{
    [Fact]
    public void GivenMultiVariants_WhenUsingFactoryDelegate_ThenCanBeResolvedOnDemand()
    {
        var factory = _serviceProvider.GetRequiredService<Func<AlertMode, IAlertService>>();

        var emailService = factory(AlertMode.Email);
        var smsService = factory(AlertMode.Sms);

        Assert.Equal("Email: Demo", emailService.Send("Demo"));
        Assert.Equal("Sms: Demo", smsService.Send("Demo"));
    }

    [Fact]
    public void GivenMultiVariants_WhenUsingFactoryClass_ThenCanBeResolvedOnDemand()
    {
        var factory = _serviceProvider.GetRequiredService<IAlertServiceFactory>();

        var emailService = factory.GetAlertService(AlertMode.Email);
        var smsService = factory.GetAlertService(AlertMode.Sms);

        Assert.Equal("Email: Demo", emailService.Send("Demo"));
        Assert.Equal("Sms: Demo", smsService.Send("Demo"));
    }

    [Fact]
    public void GivenMultiVariants_WhenUsingKeyedServices_ThenCanBeResolvedOnDemand()
    {
        var emailService = _serviceProvider.GetRequiredKeyedService<IAlertService>(AlertMode.Email);
        var smsService = _serviceProvider.GetRequiredKeyedService<IAlertService>(AlertMode.Sms);

        Assert.Equal("Email: Demo", emailService.Send("Demo"));
        Assert.Equal("Sms: Demo", smsService.Send("Demo"));
    }

    [Fact]
    public void GivenUnknownMode_WhenUsingFactoryClass_ThenThrows()
    {
        var factory = _serviceProvider.GetRequiredService<IAlertServiceFactory>();

        Assert.Throws<ArgumentOutOfRangeException>(() => factory.GetAlertService((AlertMode)5));
    }
}