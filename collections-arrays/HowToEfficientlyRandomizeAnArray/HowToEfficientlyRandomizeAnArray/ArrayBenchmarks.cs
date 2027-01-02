using BenchmarkDotNet.Attributes;

namespace HowToEfficientlyRandomizeAnArray;

[InProcess]
[RankColumn]
[MemoryDiagnoser(false)]
public class ArrayBenchmarks
{
    private const int ARRAY_SIZE = 100000;

    private int[] _sourceArray = [];
    private int[] _randomShuffleArray = [];
    private int[] _fisherYatesArray = [];

    [GlobalSetup]
    public void Setup()
    {
        _sourceArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);
        _randomShuffleArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);
        _fisherYatesArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);
    }

    [Benchmark]
    public int[] RandomizeWithRandomShuffle() =>
        ArrayFunctions.RandomizeWithRandomShuffle(_randomShuffleArray);

    [Benchmark]
    public int[] RandomizeWithLinqShuffle() =>
        ArrayFunctions.RandomizeWithLinqShuffle(_sourceArray);

    [Benchmark]
    public int[] RandomizeWithOrderByAndGuid() =>
        ArrayFunctions.RandomizeWithOrderByAndGuid(_sourceArray);

    [Benchmark]
    public int[] RandomizeWithOrderByAndRandom() =>
        ArrayFunctions.RandomizeWithOrderByAndRandom(_sourceArray);

    [Benchmark]
    public int[] RandomizeWithFisherYates() =>
        ArrayFunctions.RandomizeWithFisherYates(_fisherYatesArray);

    [Benchmark]
    public int[] RandomizeWithFisherYatesCopiedArray() =>
        ArrayFunctions.RandomizeWithFisherYatesCopiedArray(_sourceArray);
}
