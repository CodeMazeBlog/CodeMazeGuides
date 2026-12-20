namespace FactoryPatternInDependencyInjection.Relay;

public class KeyedRelayServiceFactory
{
    private readonly IServiceProvider _serviceProvider;

    public KeyedRelayServiceFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IRelayService GetRelayService(RelayMode relayMode)
    {
        return _serviceProvider.GetRequiredKeyedService<IRelayService>(relayMode);
    }
}
