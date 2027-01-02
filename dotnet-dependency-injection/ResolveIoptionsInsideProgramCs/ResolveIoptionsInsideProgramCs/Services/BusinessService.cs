namespace ResolveIoptionsInsideProgramCs.Services;

using Microsoft.Extensions.Options;
using ResolveIoptionsInsideProgramCs.DTOs;

public class BusinessService(IOptions<MySettings> options, string tenant) : IBusinessService
{
    public SettingsDto GetMySettings()
    {
        return new(tenant, options.Value.ImportantSetting);
    }
}
