using System.Collections.Concurrent;

namespace Tests;

public class ConcurrentStackTests
{
    [Fact]
    public void When_PushRangeIsCalled_Then_LastArrayItemIsOnTop()
    {
        var stack = new ConcurrentStack<int>();

        stack.PushRange([1, 2, 3, 4]);

        Assert.Equal([4, 3, 2, 1], stack.ToArray());
    }

    [Fact]
    public void When_ArrayIsLargerThanStack_Then_TryPopRangePopsWhatIsThere()
    {
        var stack = new ConcurrentStack<int>([1, 2]);
        var outputArr = new int[3];

        var poppedItemsCount = stack.TryPopRange(outputArr);

        Assert.Equal(2, poppedItemsCount);
        Assert.Equal([2, 1, 0], outputArr);
    }

    [Fact]
    public void When_StackIsEmpty_Then_TryMethodsReturnFalse()
    {
        var stack = new ConcurrentStack<int>();

        Assert.False(stack.TryPeek(out _));
        Assert.False(stack.TryPop(out _));
        Assert.True(stack.IsEmpty);
    }

    [Fact]
    public void When_ItemIsPushedDuringForeach_Then_LoopSeesTheSnapshot()
    {
        var stack = new ConcurrentStack<int>([1, 2, 3]);
        var seen = new List<int>();

        foreach (var item in stack)
        {
            seen.Add(item);
            stack.Push(item * 10);
        }

        Assert.Equal([3, 2, 1], seen);
        Assert.Equal(6, stack.Count);
    }
}
