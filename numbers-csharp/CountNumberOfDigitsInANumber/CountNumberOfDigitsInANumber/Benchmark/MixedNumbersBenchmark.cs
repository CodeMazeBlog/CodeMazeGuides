using BenchmarkDotNet.Attributes;

namespace CountNumberOfDigitsInANumber.Benchmark
{
    [InProcess]
    [Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
    public class MixedNumbersBenchmark
    {
        private int[] _numbers = [];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            _numbers = new int[10_000];

            for (int i = 0; i < _numbers.Length; i++)
            {
                int digits = random.Next(1, 10);
                int upperBound = (int)Math.Pow(10, digits);
                _numbers[i] = random.Next(upperBound / 10, upperBound);
            }
        }

        [Benchmark(OperationsPerInvoke = 10_000)]
        public int Fast()
        {
            int total = 0;
            foreach (int number in _numbers)
            {
                total += DigitCounter.GetFastCount(number);
            }

            return total;
        }

        [Benchmark(OperationsPerInvoke = 10_000)]
        public int BitManipulation()
        {
            int total = 0;
            foreach (int number in _numbers)
            {
                total += DigitCounter.GetBitManipulationCount(number);
            }

            return total;
        }

        [Benchmark(OperationsPerInvoke = 10_000)]
        public int IfChain()
        {
            int total = 0;
            foreach (int number in _numbers)
            {
                total += DigitCounter.GetIfChainCount(number);
            }

            return total;
        }

        [Benchmark(OperationsPerInvoke = 10_000)]
        public int Iterative()
        {
            int total = 0;
            foreach (int number in _numbers)
            {
                total += DigitCounter.GetIterativeCount(number);
            }

            return total;
        }
    }
}
