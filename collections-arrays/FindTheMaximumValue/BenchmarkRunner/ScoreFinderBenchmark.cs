using BenchmarkDotNet.Attributes;
using FindTheMaximumValue;

namespace BenchmarkRunner;

[InProcess]
public class ScoreFinderBenchmark
{
    private readonly ElementFinder _elementFinder = new();
    private Score[] _scores = [];

    [GlobalSetup]
    public void Setup()
    {
        _scores = FillScores(1000 * 100);
    }

    private static Score[] FillScores(int length)
    {
        var random = new Random(42);
        var scores = new Score[length];
        for (int index = 0; index < length; index++)
            scores[index] = new Score($"Player {index}", random.Next(0, 1000));

        return scores;
    }

    [Benchmark]
    public Score GetLargestElementUsingMax()
    {
        return _elementFinder.GetLargestElementUsingMax(_scores);
    }

    [Benchmark]
    public Score GetLargestElementUsingOrderByDescending()
    {
        return _elementFinder.GetLargestElementUsingOrderByDescending(_scores);
    }

    [Benchmark]
    public Score GetLargestElementUsingMaxBy()
    {
        return _elementFinder.GetLargestElementUsingMaxBy(_scores);
    }

    [Benchmark]
    public Score GetLargestElementUsingFor()
    {
        return _elementFinder.GetLargestElementUsingFor(_scores);
    }
}
