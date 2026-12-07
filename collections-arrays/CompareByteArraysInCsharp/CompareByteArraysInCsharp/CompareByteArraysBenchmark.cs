using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Order;

namespace CompareByteArraysInCsharp;

[InProcess]
[MemoryDiagnoser]
[RankColumn]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByParams)]
public class CompareByteArraysBenchmark
{
    private readonly Random _rand = new();
    private readonly CompareByteArrays _compareByteArrays = new();

    public IEnumerable<object[]> SampleByteArray()
    {
        yield return new object[]
        {
            GenerateOrderedArray(true, false, 10000000),
            GenerateOrderedArray(true, false, 10000000),
            "Best Case"
        };

        yield return new object[]
        {
            GenerateOrderedArray(false, true, 10000000),
            GenerateOrderedArray(false, true, 10000000),
            "Average Case"
        };

        yield return new object[]
        {
            GenerateOrderedArray(false, false, 10000000),
            GenerateOrderedArray(false, false, 10000000),
            "Worst Case"
        };
    }

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingSequenceEqual(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingSequenceEqual(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingExcept(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingExcept(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingForLoop(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingForLoop(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingBinaryEquality(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingBinaryEquality(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingIStructuralEquatable(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingIStructuralEquatable(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingPInvoke(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingPInvoke(firstArray, secondArray);

    [Benchmark]
    [ArgumentsSource(nameof(SampleByteArray))]
    public bool CompareUsingFixedTimeEquals(byte[] firstArray, byte[] secondArray, string arrayName)
        => _compareByteArrays.CompareUsingFixedTimeEquals(firstArray, secondArray);

    private unsafe byte[] GenerateOrderedArray(bool firstElement, bool middleElement, int size)
    {
        var byteArray = new byte[size * sizeof(int)];

        fixed (byte* bytePtr = byteArray)
        {
            int* intPtr = (int*)bytePtr;

            for (int i = 0; i < size; i++)
            {
                if (firstElement && i == 0)
                {
                    intPtr[i] = _rand.Next();
                }
                else if (middleElement && i == (size / 2))
                {
                    intPtr[i] = _rand.Next();
                }
                else
                {
                    intPtr[i] = i;
                }
            }
        }

        return byteArray;
    }
}