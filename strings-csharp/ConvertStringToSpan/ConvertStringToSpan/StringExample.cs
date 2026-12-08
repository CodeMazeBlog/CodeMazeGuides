using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace ConvertStringToSpan
{
    [InProcess]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [MemoryDiagnoser]
    public class StringExample
    {
        private string _myString = "Hello, World!";

        [Benchmark]
        public Span<char> ConvertStringToSpanUsingToCharArray()
        {
            var charArray = _myString.ToCharArray();

            return charArray;
        }

        [Benchmark]
        public unsafe Span<char> ConvertStringToSpanUsingUnsafe()
        {
            fixed (char* ptr = _myString)
            {
                return new Span<char>(ptr, _myString.Length);
            }
        }

        [Benchmark]
        public ReadOnlySpan<char> ConvertStringToReadOnlySpanUsingAsSpan()
        {
            var span = _myString.AsSpan();

            return span;
        }

        [Benchmark]
        public Span<char> ConvertStringToSpanUsingAsSpan()
        {
            var span = _myString.AsSpan();

            return span.ToArray();
        }

        [Benchmark]
        public ReadOnlySpan<char> ConvertStringToSpan()
        {
            ReadOnlySpan<char> span = _myString;

            return span;
        }

        public ReadOnlySpan<char> SliceStringUsingAsSpan()
        {
            return _myString.AsSpan(7, 5);
        }
    }
}
