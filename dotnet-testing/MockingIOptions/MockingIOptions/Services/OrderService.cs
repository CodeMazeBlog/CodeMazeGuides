using Microsoft.Extensions.Options;
using MockingIOptions.Configuration;

namespace MockingIOptions.Services;

public class OrderService(IOptionsMonitor<DatabaseConfiguration> monitor)
{
    public string GetConnectionString() => monitor.CurrentValue.ConnectionString;
}
