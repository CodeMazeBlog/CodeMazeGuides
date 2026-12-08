using BenchmarkDotNet.Attributes;
using ConvertString2Int;

namespace BenchmarkRunner;

[InProcess]
public class ConvertString2IntBenchmark
{
    [Params("3", "2147483647")]
    public string StrValue { get; set; } = "3";

    [Benchmark]
    public int BenchmarkIntParse() => int.Parse(StrValue);

    [Benchmark]
    public int BenchmarkIntTryParse()
    {
        int.TryParse(StrValue, out var number);

        return number;
    }

    [Benchmark]
    public int BenchmarkConvertToInt32() => Convert.ToInt32(StrValue);

    [Benchmark]
    public int BenchmarkCustomConvert() => CustomConvert.Parse(StrValue);
}
