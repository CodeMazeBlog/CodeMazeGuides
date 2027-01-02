using System.Collections;
using System.Globalization;
using HashtableExamples;

namespace Tests;

public class QueueStackHashtableTests
{
    public QueueStackHashtableTests()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }

    [Fact]
    public void WhenQueueExamplesRuns_ThenTheFirstElementInIsTheFirstElementOut()
    {
        var lines = ConsoleRunner.Run("QueueExamples");

        Assert.Equal(
            ["0", "0",
             "54", "John", "54.1",
             "Removed element is: 54", "", "17", "92",
             "Returned element is: 54", "", "54", "17", "92", "0"], lines);
    }

    [Fact]
    public void WhenStackExamplesRuns_ThenTheLastElementInIsTheFirstElementOut()
    {
        var lines = ConsoleRunner.Run("StackExamples");

        Assert.Equal(
            ["0", "0",
             "124.87", "Fifty Five", "328",
             "Element removed from a collection is: 124", "", "55", "328",
             "Element returned from a collection is: 124", "", "124", "55", "328", "0"], lines);
    }

    [Fact]
    public void WhenHashtableExamplesRuns_ThenEveryKeyIsPrintedWithItsOwnValue()
    {
        var lines = ConsoleRunner.Run("HashtableExamples");

        // A Hashtable doesn't promise an order, so the lines of one loop are sorted before the comparison.
        Assert.Equal(16, lines.Length);
        Assert.Equal(["Key: First, value: 174", "Key: Second, value: Sixty", "Key: Third, value: 124.24"], Sorted(lines[0..3]));
        Assert.Equal(["Key: First, value: 174", "Key: Third, value: 124.24"], Sorted(lines[3..5]));
        Assert.Equal(
            ["Collection contains key: Second and its value is Sixty", "Collection contains value: 174", "3", "0"], lines[5..9]);
        Assert.Equal(["First", "Second", "Third"], Sorted(lines[9..12]));
        Assert.Equal("", lines[12]);
        Assert.Equal(["124.24", "174", "Sixty"], Sorted(lines[13..16]));
    }

    [Fact]
    public void WhenQueueIsEmpty_ThenDequeueAndPeekThrowAndTryDequeueReturnsFalse()
    {
        Queue<int> queue = new Queue<int>();

        Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
        Assert.Throws<InvalidOperationException>(() => queue.Peek());
        Assert.False(queue.TryDequeue(out int number));
        Assert.Equal(0, number);
    }

    [Fact]
    public void WhenStackIsEmpty_ThenPopAndPeekThrowAndTryPopReturnsFalse()
    {
        Stack<int> stack = new Stack<int>();

        Assert.Throws<InvalidOperationException>(() => stack.Pop());
        Assert.Throws<InvalidOperationException>(() => stack.Peek());
        Assert.False(stack.TryPop(out int number));
        Assert.Equal(0, number);
    }

    [Fact]
    public void WhenKeyAlreadyExistsInHashtable_ThenAddThrows()
    {
        Hashtable hashTable = new Hashtable();
        hashTable.Add(Element.First, 174);

        Assert.Throws<ArgumentException>(() => hashTable.Add(Element.First, 5));
    }

    [Fact]
    public void WhenKeyDoesNotExistInHashtable_ThenTheValueIsNull()
    {
        Hashtable hashTable = new Hashtable();

        Assert.Null(hashTable[Element.First]);
    }

    [Fact]
    public void WhenKeyDoesNotExist_ThenRemoveDoesNothing()
    {
        Hashtable hashTable = new Hashtable();
        hashTable.Add(Element.First, 174);

        hashTable.Remove(Element.Second);

        Assert.True(hashTable.ContainsKey(Element.First));
    }

    private static string[] Sorted(string[] lines)
    {
        return lines.Order(StringComparer.Ordinal).ToArray();
    }
}
