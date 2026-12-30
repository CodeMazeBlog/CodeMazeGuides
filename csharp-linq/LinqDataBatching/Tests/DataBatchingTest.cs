using App;

namespace Tests;

public class DataBatchingTest
{
    private readonly List<int> _data = Enumerable.Range(0, 10000).ToList();

    [Fact]
    public void WhenBatchingByTraditional_ThenReturnsCorrectNumberOfBatches()
    {
        var batches = _data.BatchByTraditional(100);

        Assert.Equal(100, batches.Count);
    }

    [Fact]
    public void WhenBatchingByLinq_ThenReturnsCorrectNumberOfBatches()
    {
        var batches = _data.BatchByLinq(100);

        Assert.Equal(100, batches.Count);
    }

    [Fact]
    public void WhenBatchingByChunk_ThenReturnsCorrectNumberOfBatches()
    {
        var batches = _data.BatchByChunk(100).ToList();

        Assert.Equal(100, batches.Count);
    }

    [Fact]
    public void WhenSourceDoesNotDivideEvenly_ThenAllMethodsReturnTheSameBatches()
    {
        int[] source = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        int[][] expected = [[1, 2, 3, 4], [5, 6, 7, 8], [9, 10]];

        Assert.Equal(expected, source.BatchByTraditional(4).Select(b => b.ToArray()));
        Assert.Equal(expected, source.BatchByLinq(4).Select(b => b.ToArray()));
        Assert.Equal(expected, source.BatchByChunk(4));
    }

    [Fact]
    public void WhenSourceChangesBeforeIteration_ThenOnlyChunkSeesTheChange()
    {
        var source = new List<int> { 1, 2, 3, 4 };
        var traditional = source.BatchByTraditional(2);
        var linq = source.BatchByLinq(2);
        var chunks = source.BatchByChunk(2);

        source.Add(5);

        Assert.Equal(2, traditional.Count);
        Assert.Equal(2, linq.Count);
        Assert.Equal(3, chunks.Count());
    }

    [Fact]
    public void WhenBatchElementIsReplaced_ThenSourceIsUnchanged()
    {
        var batch = _data.BatchByChunk(100).First();

        batch[0] = -1;

        Assert.Equal(0, _data[0]);
    }

    [Fact]
    public void WhenBatchSizeIsZero_ThenEachMethodReactsDifferently()
    {
        Assert.Single(_data.BatchByTraditional(0));
        Assert.Throws<DivideByZeroException>(() => { _data.BatchByLinq(0); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _data.BatchByChunk(0); });
    }
}