using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using RemoveDuplicatesFromAnArray;

namespace BenchmarkRunner
{
    [InProcess]
    [RankColumn]
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    public class RemoveDuplicateElementsBenchmark
    {
        private readonly RemoveDuplicateElements _duplicatesRemoval = new();
        private string[] _source = [];

        [Params(10, 1_000)]
        public int Length { get; set; }

        // How many different values the array holds, in percent of its length
        [Params(10, 100)]
        public int UniquePercent { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            var uniqueCount = Math.Max(1, Length * UniquePercent / 100);

            _source = Enumerable.Range(0, Length).Select(i => $"value{i % uniqueCount}").ToArray();
        }

        [Benchmark]
        public string[] DistinctLINQMethod() => _duplicatesRemoval.WithDistinctLINQMethod(_source);

        [Benchmark]
        public string[] GroupByAndSelectLINQMethod() => _duplicatesRemoval.WithGroupByAndSelectLINQMethod(_source);

        [Benchmark]
        public string[] HashingMethod() => _duplicatesRemoval.ByHashing(_source);

        [Benchmark]
        public string[] ConversionToHashSet() => _duplicatesRemoval.ByConvertingToHashSet(_source);

        // The two loop methods overwrite their input, so each call gets its own copy
        [Benchmark]
        public string[] IterationAndShifting() => _duplicatesRemoval.IterationAndShiftingElements([.. _source]);

        [Benchmark]
        public string[] IterationAndSwapping() => _duplicatesRemoval.IterationAndSwappingElements([.. _source]);

        [Benchmark]
        public string[] IterationWithDictionary() => _duplicatesRemoval.IterationWithDictionary(_source);

        [Benchmark]
        public string[] IterationWithDictionaryOpt() => _duplicatesRemoval.IterationWithDictionaryOpt(_source);

        [Benchmark]
        public string[] RecursiveMethod() => _duplicatesRemoval.RecursiveMethod(_source);
    }
}
