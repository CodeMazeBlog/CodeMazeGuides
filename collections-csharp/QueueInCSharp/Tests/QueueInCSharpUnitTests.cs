using QueueInCSharp;
using QueueInCSharp.Models;
using System.Collections;
using Xunit;

namespace Tests;

public class QueueInCSharpUnitTests
{
    [Fact]
    public void WhenPeekElement_ThenQueueCountIsSame()
    {
        var orders = QueueOperations.CreateOrders();

        Assert.Equal("Ana", orders.Peek().ClientName);
        Assert.Equal(3, orders.Count);
    }

    [Fact]
    public void WhenDequeueElement_ThenQueueCountIsLessByOne()
    {
        var orders = QueueOperations.CreateOrders();

        Assert.Equal("Ana", orders.Dequeue().ClientName);
        Assert.Equal(2, orders.Count);
    }

    [Fact]
    public void WhenClearQueue_ThenQueueIsEmpty()
    {
        var orders = QueueOperations.CreateOrders();
        orders.Clear();

        Assert.Empty(orders);
    }

    [Fact]
    public void WhenEnumerateQueue_ThenNothingIsRemoved()
    {
        var orders = QueueOperations.CreateOrders();

        Assert.Equal(5, QueueOperations.GetOrderTotalPriceByClient(orders, "Bob"));
        Assert.Null(QueueOperations.GetOrderTotalPriceByClient(orders, "Mia"));
        Assert.Equal(3, orders.Count);
    }

    [Fact]
    public void WhenQueueIsEmpty_ThenDequeueAndPeekThrowAndTryMethodsReturnFalse()
    {
        var queue = new Queue<int>();

        Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
        Assert.Throws<InvalidOperationException>(() => queue.Peek());
        Assert.False(queue.TryDequeue(out var dequeued));
        Assert.False(queue.TryPeek(out var peeked));
        Assert.Equal(0, dequeued);
        Assert.Equal(0, peeked);
    }

    [Fact]
    public void WhenCapacityIsExceeded_ThenGenericQueueDoublesIt()
    {
        var queue = new Queue<int>(5);

        for (var i = 1; i <= 6; i++)
        {
            queue.Enqueue(i);
        }

        Assert.Equal(10, queue.Capacity);

        queue.TrimExcess();
        Assert.Equal(6, queue.Capacity);
    }

    [Fact]
    public void WhenConvertQueue_ThenOrderIsKept()
    {
        var queue = new Queue<int>([3, 2, 4]);

        Assert.Equal([3, 2, 4], queue.ToList());
        Assert.Equal([3, 2, 4], queue.ToArray());
    }

    [Fact]
    public void WhenClientNameRepeats_ThenToDictionaryThrows()
    {
        var orders = QueueOperations.CreateOrders();
        orders.Enqueue(new Order("Ana", ["Juice"], 4));

        Assert.Throws<ArgumentException>(() => orders.ToDictionary(x => x.ClientName));
    }

    [Fact]
    public void WhenSynchronized_ThenWrapperReportsIt()
    {
        var items = new Queue();

        Assert.False(items.IsSynchronized);
        Assert.True(Queue.Synchronized(items).IsSynchronized);
    }

    [Fact]
    public void WhenUsePriorityQueue_ThenLowestPriorityComesFirst()
    {
        var orders = QueueOperations.CreateOrders();
        var priorityOrders = new PriorityQueue<Order, int>();

        priorityOrders.Enqueue(orders.Dequeue(), 2);
        priorityOrders.Enqueue(orders.Dequeue(), 1);
        priorityOrders.Enqueue(orders.Dequeue(), 3);

        Assert.Equal("George", priorityOrders.Dequeue().ClientName);
        Assert.Equal("Ana", priorityOrders.Dequeue().ClientName);
        Assert.Equal("Bob", priorityOrders.Dequeue().ClientName);
    }
}
