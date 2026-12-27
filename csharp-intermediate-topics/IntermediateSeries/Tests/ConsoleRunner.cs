using System.Reflection;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Tests;

// Starts the Main method of one sample with prepared input lines and returns what it printed.
public static class ConsoleRunner
{
    public static string[] Run(string project, params string[] inputLines)
    {
        var originalIn = Console.In;
        var originalOut = Console.Out;
        using var output = new StringWriter();

        try
        {
            Console.SetIn(new StringReader(string.Join(Environment.NewLine, inputLines)));
            Console.SetOut(output);

            var main = Assembly.Load(project).EntryPoint!;
            object?[]? arguments = main.GetParameters().Length == 0 ? null : [Array.Empty<string>()];
            main.Invoke(null, BindingFlags.DoNotWrapExceptions, null, arguments, null);
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        return output.ToString().ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
    }
}
