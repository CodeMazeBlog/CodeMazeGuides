using RetryLogic;

namespace Tests;

[TestClass]
public class ExecutorTests
{
    [TestMethod]
    public void GivenAnActionThatAlwaysFails_WhenExecute_ThenItRunsFourTimesAndKeepsTheCause()
    {
        var calls = 0;
        Action action = () =>
        {
            calls++;
            throw new TimeoutException("No answer");
        };

        var exception = Assert.ThrowsExactly<RetryException>(() => Executor.Execute(action, 3));

        Assert.AreEqual(4, calls);
        Assert.AreEqual("Error after 4 tries", exception.Message);
        Assert.IsInstanceOfType<TimeoutException>(exception.InnerException);
    }

    [TestMethod]
    public void GivenAnActionThatSucceeds_WhenExecute_ThenItRunsOnce()
    {
        var calls = 0;
        Action action = () => calls++;

        Executor.Execute(action, 3);

        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void GivenAFuncThatAlwaysFails_WhenExecute_ThenItRunsFourTimesAndThrows()
    {
        var calls = 0;
        Func<int> func = () =>
        {
            calls++;
            throw new TimeoutException("No answer");
        };

        Assert.ThrowsExactly<RetryException>(() => Executor.Execute(func, 3));
        Assert.AreEqual(4, calls);
    }

    [TestMethod]
    public void GivenAFuncThatFailsOnce_WhenExecute_ThenTheSecondResultIsReturned()
    {
        var calls = 0;

        var result = Executor.Execute(
            () => ++calls == 1 ? throw new TimeoutException() : 5, 3);

        Assert.AreEqual(5, result);
        Assert.AreEqual(2, calls);
    }

    [TestMethod]
    public void GivenAFilter_WhenTheExceptionIsNotTransient_ThenItIsNotRetried()
    {
        var calls = 0;
        Action action = () =>
        {
            calls++;
            throw new FormatException();
        };

        Assert.ThrowsExactly<FormatException>(
            () => Executor.Execute(action, 3, exception => exception is TimeoutException));
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public async Task GivenTwoTimeouts_WhenExecuteAsync_ThenTheThirdTrySucceeds()
    {
        var calls = 0;

        var result = await Executor.ExecuteAsync(
            _ => ++calls < 3 ? throw new TimeoutException() : Task.FromResult("Connected"),
            numberOfRetries: 3,
            firstDelay: TimeSpan.FromMilliseconds(1),
            isTransient: exception => exception is TimeoutException);

        Assert.AreEqual("Connected", result);
        Assert.AreEqual(3, calls);
    }

    [TestMethod]
    public async Task GivenOnlyTimeouts_WhenExecuteAsync_ThenItRunsFourTimesAndKeepsTheCause()
    {
        var calls = 0;

        var exception = await Assert.ThrowsExactlyAsync<RetryException>(
            () => Executor.ExecuteAsync<string>(
                _ =>
                {
                    calls++;
                    throw new TimeoutException();
                },
                numberOfRetries: 3,
                firstDelay: TimeSpan.FromMilliseconds(1),
                isTransient: exception => exception is TimeoutException));

        Assert.AreEqual(4, calls);
        Assert.IsInstanceOfType<TimeoutException>(exception.InnerException);
    }

    [TestMethod]
    public async Task GivenACanceledToken_WhenWaitingForARetry_ThenNoMoreTriesRun()
    {
        var calls = 0;
        using var source = new CancellationTokenSource();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => Executor.ExecuteAsync<string>(
                _ =>
                {
                    calls++;
                    source.Cancel();
                    throw new TimeoutException();
                },
                numberOfRetries: 3,
                firstDelay: TimeSpan.FromSeconds(5),
                isTransient: exception => exception is TimeoutException,
                source.Token));

        Assert.AreEqual(1, calls);
    }
}
