// Uncomment the line below to see the actual language version
//#error version

namespace Project1;

public class SampleClass
{
    // Params collections need C# 13, the version set in the root Directory.Build.props
    public static int Sum(params ReadOnlySpan<int> numbers)
    {
        var total = 0;

        foreach (var number in numbers)
            total += number;

        return total;
    }
}
