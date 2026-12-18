using BenchmarkDotNet.Attributes;
using FindTheMaximumValue;

namespace BenchmarkRunner;

[InProcess]
public class ElementFinderBenchmark
{
    private readonly ElementFinder _elementFinder = new();
    private int[] _sourceArray = [];

    [GlobalSetup]
    public void Setup()
    {
        _sourceArray = FillElements(1000 * 100);
    }

    private static int[] FillElements(int length)
    {
        var random = new Random(42);
        var sourceArray = new int[length];
        for (int index = 0; index < length; index++)
            sourceArray[index] = random.Next(0, 1000);

        return sourceArray;
    }

    [Benchmark]
    public int GetLargestElementUsingMax()
    {
        return _elementFinder.GetLargestElementUsingMax(_sourceArray);
    }

    [Benchmark]
    public int GetLargestElementUsingOrderByDescending()
    {
        return _elementFinder.GetLargestElementUsingOrderByDescending(_sourceArray);
    }

    [Benchmark]
    public int GetLargestElementUsingMaxBy()
    {
        return _elementFinder.GetLargestElementUsingMaxBy(_sourceArray);
    }

    [Benchmark]
    public int GetLargestElementUsingFor()
    {
        return _elementFinder.GetLargestElementUsingFor(_sourceArray);
    }
}
