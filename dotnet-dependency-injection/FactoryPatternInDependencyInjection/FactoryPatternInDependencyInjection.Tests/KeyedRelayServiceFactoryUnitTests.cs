using FactoryPatternInDependencyInjection.Relay;

namespace FactoryPatternInDependencyInjection.Tests;

public class KeyedRelayServiceFactoryUnitTests : BaseUnitTest
{
    [Fact]
    public void GivenKeyedServices_WhenUsedWithFactory_ThenResolvedByKey()
    {
        var factory = _serviceProvider.GetService<KeyedRelayServiceFactory>()!;

        var liveRelay = factory.GetRelayService(RelayMode.Live);
        var sandboxRelay = factory.GetRelayService(RelayMode.Sandbox);

        Assert.Equal("Live: Demo", liveRelay.Relay("Demo"));
        Assert.Equal("Sandbox: Demo", sandboxRelay.Relay("Demo"));
    }
}
