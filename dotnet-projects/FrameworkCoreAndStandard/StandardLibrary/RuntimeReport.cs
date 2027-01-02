using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace StandardLibrary
{
    public static class RuntimeReport
    {
        public static string Create()
        {
            var target = typeof(RuntimeReport).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();

            return $"Compiled for {target.FrameworkName}, running on {RuntimeInformation.FrameworkDescription}";
        }
    }
}
