using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Order;

namespace ListExistsInAnotherCSharp;

[InProcess]
[MemoryDiagnoser]
[RankColumn]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByParams)]
public class CompareListsMethods
{
    private const int ListSize = 10_000;

    private List<int> _firstList = [];
    private List<int> _secondList = [];

    [Params("Reversed", "Exclusive", "Middle")]
    public string ListName { get; set; } = "Reversed";

    [GlobalSetup]
    public void Setup()
    {
        _firstList = GenerateIntegerList(false, false, 0, ListSize);
        _secondList = ListName switch
        {
            "Reversed" => GenerateIntegerList(true, false, 0, ListSize),
            "Exclusive" => GenerateIntegerList(false, false, ListSize + 1, ListSize),
            _ => GenerateIntegerList(false, true, ListSize + 1, ListSize)
        };
    }

    [Benchmark]
    public bool CompareListUsingIntersect()
        => CompareListsExamples.CompareListUsingIntersect(_firstList, _secondList);

    [Benchmark]
    public bool CompareListUsingAnyContains()
        => CompareListsExamples.CompareListUsingAnyContains(_firstList, _secondList);

    [Benchmark]
    public bool CompareListUsingIteration()
        => CompareListsExamples.CompareListUsingIteration(_firstList, _secondList);

    [Benchmark]
    public bool CompareListUsingExcept()
        => CompareListsExamples.CompareListUsingExcept(_firstList, _secondList);

    [Benchmark]
    public bool CompareListUsingWhereAny()
        => CompareListsExamples.CompareListUsingWhereAny(_firstList, _secondList);

    public static List<int> GenerateIntegerList(bool useReverse, bool useMiddle, int startIndex, int size)
    {
        var integerList = new List<int>(size);
        var i = 0;

        while (i < size)
        {
            integerList.Add(startIndex);
            startIndex++;
            i++;
        }

        if (useReverse)
        {
            integerList.Reverse();
        }

        if (useMiddle)
        {
            var middleElement = size / 2;

            integerList[middleElement] = middleElement;
        }

        return integerList;
    }
}
