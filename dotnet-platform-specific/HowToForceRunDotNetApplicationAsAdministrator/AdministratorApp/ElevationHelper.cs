using System.Diagnostics;

namespace AdministratorApp;

public static class ElevationHelper
{
    public static void StartElevatedCopy()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = Environment.ProcessPath!,
            UseShellExecute = true,
            Verb = "runas"
        });
    }
}
