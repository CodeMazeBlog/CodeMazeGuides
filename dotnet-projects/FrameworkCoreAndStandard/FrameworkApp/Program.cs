using System;
using StandardLibrary;

namespace FrameworkApp
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine(RuntimeReport.Create());
        }
    }
}
