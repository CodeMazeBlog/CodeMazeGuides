using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace App;

[InProcess]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class DataBatchingBenchmarks
{
    private const int BatchSize = 100;
    private List<int> _data = [];
    private int[] _array = [];

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, 10000).ToList();
        _array = _data.ToArray();
    }

    [Benchmark]
    public List<List<int>> BatchByTraditionalBenchmark() => _data.BatchByTraditional(BatchSize);

    [Benchmark]
    public List<List<int>> BatchByLinqBenchmark() => _data.BatchByLinq(BatchSize);

    [Benchmark]
    public List<int[]> BatchByChunkBenchmark() => _data.BatchByChunk(BatchSize).ToList();

    [Benchmark]
    public List<int[]> BatchByChunkFromArrayBenchmark() => _array.BatchByChunk(BatchSize).ToList();

    public static Summary RunBenchmarks()
    {
        return BenchmarkRunner.Run<DataBatchingBenchmarks>();
    }
}