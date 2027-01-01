using BenchmarkDotNet.Attributes;

namespace CountNumberOfDigitsInANumber.Benchmark
{
    [InProcess]
    [Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
    public class DigitCounterScalingBenchmark
    {
        [Params(1, 12, 123, 1_234, 12_345)]
        public int N;

        [Benchmark]
        public int Iterative() => DigitCounter.GetIterativeCount(N);

        [Benchmark]
        public int Recursive() => DigitCounter.GetRecursiveCount(N);

        [Benchmark]
        public int Log10() => DigitCounter.GetLog10Count(N);

        [Benchmark]
        public int String() => DigitCounter.GetStringLengthCount(N);

        [Benchmark]
        public int IfChain() => DigitCounter.GetIfChainCount(N);

        [Benchmark]
        public int BitManipulation() => DigitCounter.GetBitManipulationCount(N);

        [Benchmark]
        public int Fast() => DigitCounter.GetFastCount(N);
    }
}
