using ConditionalDependencyResolution.Alert;
using ConditionalDependencyResolution.Message;
using ConditionalDependencyResolution.Payment;
using ConditionalDependencyResolution.Pricing;
using ConditionalDependencyResolution.Relay;

namespace ConditionalDependencyResolution;

public class Helper
{
    public static IServiceProvider CreateServiceProvider()
    {
        var builder = Host.CreateApplicationBuilder();

        ConfigureServices(builder.Services, builder.Configuration);

        var host = builder.Build();

        return host.Services;
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        RegisterMessageService(services);
        RegisterRelayService(services, configuration);

        services.AddTransient<SmsAlertService>();
        services.AddTransient<EmailAlertService>();

        services.AddTransient<Func<AlertMode, IAlertService>>(sp =>
        {
            return (mode) => mode switch
            {
                AlertMode.Email => sp.GetRequiredService<EmailAlertService>(),
                AlertMode.Sms => sp.GetRequiredService<SmsAlertService>(),
                _ => throw new ArgumentOutOfRangeException(nameof(mode)),
            };
        });

        services.AddTransient<IAlertService, SmsAlertService>();
        services.AddTransient<IAlertService, EmailAlertService>();
        services.AddTransient<IAlertServiceFactory, AlertServiceFactory>();

        services.AddKeyedTransient<IAlertService, SmsAlertService>(AlertMode.Sms);
        services.AddKeyedTransient<IAlertService, EmailAlertService>(AlertMode.Email);

        services.AddTransient<GatewayOne>();
        services.AddTransient<GatewayTwo>();
        services.AddTransient<IPaymentGatewayAdapter, PaymentGatewayAdapter>();

        services.AddScoped<CustomerContext>();
        services.AddTransient<StandardPricingService>();
        services.AddTransient<PremiumPricingService>();
        services.AddTransient<IPricingService, PricingServiceProxy>();
    }

    private static void RegisterRelayService(IServiceCollection services, IConfiguration configuration)
    {
        var sandbox = configuration.GetValue<bool>("Sandbox");

        if (sandbox)
            services.AddTransient<IRelayService, SandboxRelayService>();
        else
            services.AddTransient<IRelayService, LiveRelayService>();
    }

    private static void RegisterMessageService(IServiceCollection services)
    {
#if DEBUG
        services.AddTransient<IMessageService, VerboseMessageService>();
#else
        services.AddTransient<IMessageService, MessageService>();
#endif
    }
}