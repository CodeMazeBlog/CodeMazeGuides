using BenchmarkDotNet.Attributes;

namespace ValidateNumberIsPositiveOrNegative
{
    [InProcess]
    [MemoryDiagnoser(true)]
    [Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class BenchmarkTester
    {
        private int[] data = [];

        [GlobalSetup]
        public void GlobalSetup()
        {
            data = Enumerable.Range(-500, 1000).ToArray();
        }

        [Benchmark]
        public int ConditionalMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingConditionalMethod(data[i]);
            }

            return sum;
        }

        [Benchmark]
        public int LeftShiftMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingLeftShiftMethod(data[i]);
            }

            return sum;
        }

        [Benchmark]
        public int RightShiftMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingRightShiftMethod(data[i]);
            }

            return sum;
        }

        [Benchmark]
        public int MathAbsMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingMathAbsMethod(data[i]);
            }

            return sum;
        }

        [Benchmark]
        public int MathSignMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingMathSignMethod(data[i]);
            }

            return sum;
        }

        [Benchmark]
        public int BuiltInMethod()
        {
            var sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += NumberValidation.IsPositiveOrNegativeUsingBuiltInMethod(data[i]);
            }

            return sum;
        }
    }
}
