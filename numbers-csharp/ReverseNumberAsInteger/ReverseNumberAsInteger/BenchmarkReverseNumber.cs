using BenchmarkDotNet.Attributes;

namespace ReverseNumberAsInteger
{
    [InProcess]
    [MemoryDiagnoser]
    [Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
    [HideColumns(["Job", "Error", "StdDev", "Median", "Alloc Ratio", "Gen1"])]
    public class BenchmarkReverseNumber
    {
        readonly int num = 123456789;

        [Benchmark]
        public int DigitExtractAndReconstruct_Int() => ReverseNumbers.ReverseUsingDigitExtractionAndReconstruction(num);

        [Benchmark]
        public int Recursion_Int() => ReverseNumbers.ReverseUsingRecursion(num);

        [Benchmark]
        public int MathPow_Int() => ReverseNumbers.ReverseUsingMathPow(num);

        [Benchmark]
        public int SwappingDigits_Int() => ReverseNumbers.ReverseBySwappingDigits(num);

        [Benchmark (Baseline = true)]
        public int ReverseAsString_Int() => ReverseNumbers.ReverseAsString(num);
    }
}
