using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace CheckIfStringArrayContainsAValueAndGetIndex;

[InProcess]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class CheckMethodsBenchMark
{
    private const string Value = "jane doe";
    private string[] _stringArray = [];

    [GlobalSetup]
    public void Setup()
    {
        _stringArray = [.. Enumerable.Range(1, 999).Select(i => $"item {i}"), Value];
    }

    [Benchmark]
    public int ForLoop()
    {
        int index = -1;
        for (int i = 0; i < _stringArray.Length; i++)
        {
            if (_stringArray[i] == Value)
            {
                index = i;
                break;
            }
        }

        return index;
    }

    [Benchmark]
    public int ForEachLoop()
    {
        int index = -1;
        int step = 0;
        foreach (var item in _stringArray)
        {
            if (item == Value)
            {
                index = step;
                break;
            }
            step++;
        }

        return index;
    }

    [Benchmark]
    public int ArrayIndexOf()
    {
        int index = Array.IndexOf(_stringArray, Value);

        return index;
    }

    [Benchmark]
    public int ArrayFindIndex()
    {
        int index = Array.FindIndex(_stringArray, str => str == Value);

        return index;
    }
}