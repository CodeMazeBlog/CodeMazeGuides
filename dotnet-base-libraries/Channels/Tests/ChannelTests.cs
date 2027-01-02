using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Xunit;

namespace Tests;

public class ChannelTests
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task GivenAProducer_WhenProducingItems_ThenAllItemsReachTheChannelInOrder()
    {
        var channel = Channel.CreateUnbounded<string>();

        await new Producer(channel.Writer).ProduceWorkAsync().WaitAsync(_timeout);

        string[] expected = ["Make a coffee", "Read CodeMaze articles", "Go for a run", "Eat lunch"];
        Assert.Equal(expected, await ReadAllAsync(channel.Reader));
    }

    [Fact]
    public async Task GivenAConsumer_WhenTheChannelIsComplete_ThenItReadsTheItemsAndEnds()
    {
        var channel = Channel.CreateUnbounded<string>();
        channel.Writer.TryWrite("Make a coffee");
        channel.Writer.Complete();

        await new Consumer(channel.Reader).ConsumeWorkAsync().WaitAsync(_timeout);

        Assert.True(channel.Reader.Completion.IsCompletedSuccessfully);
    }

    [Theory]
    [InlineData(BoundedChannelFullMode.Wait, new[] { 1, 2 }, new[] { true, true, false, false }, new int[0])]
    [InlineData(BoundedChannelFullMode.DropNewest, new[] { 1, 4 }, new[] { true, true, true, true }, new[] { 2, 3 })]
    [InlineData(BoundedChannelFullMode.DropOldest, new[] { 3, 4 }, new[] { true, true, true, true }, new[] { 1, 2 })]
    [InlineData(BoundedChannelFullMode.DropWrite, new[] { 1, 2 }, new[] { true, true, true, true }, new[] { 3, 4 })]
    public async Task GivenAFullChannel_WhenWritingMoreItems_ThenFullModeDecidesWhatStays(
        BoundedChannelFullMode fullMode, int[] expectedItems, bool[] expectedResults, int[] expectedDropped)
    {
        var dropped = new List<int>();
        var channel = Channel.CreateBounded<int>(
            new BoundedChannelOptions(2) { FullMode = fullMode }, dropped.Add);

        var results = Enumerable.Range(1, 4).Select(channel.Writer.TryWrite).ToArray();
        channel.Writer.Complete();

        Assert.Equal(expectedResults, results);
        Assert.Equal(expectedItems, await ReadAllAsync(channel.Reader));
        Assert.Equal(expectedDropped, dropped);
    }

    [Fact]
    public async Task GivenAFailedProducer_WhenReadingAllItems_ThenTheConsumerGetsTheItemsAndTheException()
    {
        var channel = Channel.CreateUnbounded<string>();
        channel.Writer.TryWrite("Make a coffee");
        channel.Writer.Complete(new InvalidOperationException("The to-do list is gone"));

        var received = new List<string>();
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await foreach (var todo in channel.Reader.ReadAllAsync())
            {
                received.Add(todo);
            }
        });

        Assert.Equal("Make a coffee", Assert.Single(received));
        Assert.Equal("The to-do list is gone", exception.Message);
    }

    [Fact]
    public async Task GivenACanceledToken_WhenWorking_ThenTheProducerClosesTheChannelAndTheConsumerStops()
    {
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        var channel = Channel.CreateBounded<string>(1);

        var producing = new Producer(channel.Writer).ProduceWorkAsync(cancellation.Token);
        var consuming = new Consumer(channel.Reader).ConsumeWorkAsync(cancellation.Token);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => consuming.WaitAsync(_timeout));
        await producing.WaitAsync(_timeout);
        Assert.False(channel.Writer.TryWrite("Too late"));
    }

    [Fact]
    public async Task GivenTwoConsumers_WhenReadingOneChannel_ThenEachItemIsReadOnce()
    {
        var channel = Channel.CreateBounded<int>(1);
        var first = ReadAllAsync(channel.Reader);
        var second = ReadAllAsync(channel.Reader);

        using var cancellation = new CancellationTokenSource(_timeout);
        for (var item = 1; item <= 10; item++)
        {
            await channel.Writer.WriteAsync(item, cancellation.Token);
        }
        channel.Writer.Complete();

        var received = (await first).Concat(await second).Order();
        Assert.Equal(Enumerable.Range(1, 10), received);
    }

    private static async Task<List<T>> ReadAllAsync<T>(ChannelReader<T> reader)
    {
        using var cancellation = new CancellationTokenSource(_timeout);
        var items = new List<T>();

        await foreach (var item in reader.ReadAllAsync(cancellation.Token))
        {
            items.Add(item);
        }

        return items;
    }
}
