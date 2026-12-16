using System;
using System.Threading.Tasks;
using Xunit;

namespace AwaitTaskVsReturnTaskTests;

public class StackTraceUnitTest
{
    [Fact]
    public async Task GivenFailingTask_WhenAwaited_ThenStackTraceContainsCallingMethod()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(GetDataAsync);

        Assert.Contains($"{nameof(GetDataAsync)}()", exception.StackTrace);
    }

    [Fact]
    public async Task GivenFailingTask_WhenReturned_ThenStackTraceSkipsCallingMethod()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(GetData);

        Assert.DoesNotContain($"{nameof(GetData)}()", exception.StackTrace);
    }

    private static async Task<string> GetDataAsync()
    {
        return await FetchAsync();
    }

    private static Task<string> GetData()
    {
        return FetchAsync();
    }

    private static async Task<string> FetchAsync()
    {
        await Task.Delay(10);

        throw new InvalidOperationException("The data source is offline");
    }
}
