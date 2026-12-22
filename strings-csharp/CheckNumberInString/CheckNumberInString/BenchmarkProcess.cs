using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;

namespace CheckNumberInString;

[InProcess]
[Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
[MemoryDiagnoser]
[HideColumns(Column.RatioSD, Column.AllocRatio)]
public class BenchmarkProcess
{
    private string _inputString = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        _inputString = "The price is $42.75 for two items and $18.50 for one item.";
    }

    [Benchmark]
    public string ExtractNumberUsingRegExMethod()
    {
        return ExtractNumber.ExtractNumberUsingRegEx(_inputString);
    }

    [Benchmark(Baseline = true)]
    public string ExtractNumberUsingLinqMethod()
    {
        return ExtractNumber.ExtractNumbersUsingLinq(_inputString);
    }

    [Benchmark]
    public string ExtractNumberUsingStringBuilderMethod()
    {
        return ExtractNumber.ExtractNumberUsingStringBuilder(_inputString);
    }

    [Benchmark]
    public string ExtractNumberUsingSpanMethod()
    {
        return ExtractNumber.ExtractNumberUsingSpan(_inputString);
    }
}