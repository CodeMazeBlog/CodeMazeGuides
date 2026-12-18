using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using RemoveFromListWhileIterating;

namespace RemoveFromListWhileIteratingBenchmark;

[InProcess]
[MemoryDiagnoser]
public class RemoveFromListWhileIteratingBenchmark
{
    private List<int> _sourceList = [];

    [Params(1_000, 10_000, 100_000)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _sourceList = Enumerable.Range(1, Size).ToList();
    }

    [Benchmark]
    public List<int> RunReverseIterate()
    {
        return RemoveFromListWhileIteratingProgram.ReverseIterate(new List<int>(_sourceList));
    }

    [Benchmark]
    public List<int> RunSimpleIterateRemoveWithToList()
    {
        return RemoveFromListWhileIteratingProgram.SimpleIterateRemoveWithToList(new List<int>(_sourceList));
    }

    [Benchmark(Baseline = true)]
    public List<int> RunOneLineRemoveAll()
    {
        return RemoveFromListWhileIteratingProgram.OneLineRemoveAll(new List<int>(_sourceList));
    }

    [Benchmark]
    public List<int> RunFilterToNewList()
    {
        return RemoveFromListWhileIteratingProgram.FilterToNewList(_sourceList);
    }

    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<RemoveFromListWhileIteratingBenchmark>();
    }
}
