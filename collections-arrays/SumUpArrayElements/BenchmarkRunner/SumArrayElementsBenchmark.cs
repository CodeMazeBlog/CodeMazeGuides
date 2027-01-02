using BenchmarkDotNet.Attributes;
using SumUpArrayElements;

namespace BenchmarkRunner;

[InProcess]
public class SumArrayElementsBenchmark
{
    private readonly SumArrayElements _sumArrayElements = new();
    private int[] _sourceArray = [];

    [GlobalSetup]
    public void Setup() => _sourceArray = FillElements(1_000_000);

    private static int[] FillElements(int length)
    {
        var randomArray = new int[length];
        for (int i = 0; i < length; i++)
            randomArray[i] = Random.Shared.Next(0, 1000);

        return randomArray;
    }

    [Benchmark]
    public int UsingForLoop() => _sumArrayElements.ForLoop(_sourceArray);

    [Benchmark]
    public int UsingForeachLoop() => _sumArrayElements.ForeachLoop(_sourceArray);

    [Benchmark]
    public int UsingArrayForEach() => _sumArrayElements.ArrayForEach(_sourceArray);

    [Benchmark]
    public int UsingEnumerableSum() => _sumArrayElements.EnumerableSum(_sourceArray);

    [Benchmark]
    public int UsingArraySum() => _sumArrayElements.ArraySum(_sourceArray);

    [Benchmark]
    public int UsingAggregate() => _sumArrayElements.Aggregate(_sourceArray);
}