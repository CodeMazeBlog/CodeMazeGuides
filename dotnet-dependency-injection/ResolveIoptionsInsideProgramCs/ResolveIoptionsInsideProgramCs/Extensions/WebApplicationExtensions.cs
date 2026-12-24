namespace ResolveIoptionsInsideProgramCs.Extensions;

using Microsoft.Extensions.Options;

public static class WebApplicationExtensions
{
    public static IOptions<MySettings> GetSettingsAfterBuild(this WebApplication app)
    {
        IOptions<MySettings> resolvedOptions = app.Services.GetRequiredService<IOptions<MySettings>>();

        return resolvedOptions;
    }
}
