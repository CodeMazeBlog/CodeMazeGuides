using RunAsyncMethodSynchronously;

namespace Tests;

public class RunAsyncMethodSynchronouslyUnitTests
{
    private readonly PersonService _personService;

    public RunAsyncMethodSynchronouslyUnitTests()
    {
        _personService = new PersonService();
    }

    [Theory]
    [InlineData(3)]
    public void WhenRunSynchronouslyMethodIsCalled_ThenReturnListOfPeople(int count)
    {
        var actual = _personService.GetPeople();

        Assert.Equal(count, actual.Count);
    }

    [Theory]
    [InlineData(3)]
    public void WhenWaitMethodIsCalled_ThenReturnListOfPeople(int count)
    {
        var actual = _personService.GetPeopleUsingWaitMethod();

        Assert.Equal(count, actual.Count);
    }

    [Theory]
    [InlineData(3)]
    public void WhenResultPropertyIsUsed_ThenReturnListOfPeople(int count)
    {
        var actual = _personService.GetPeopleUsingResultMethod();

        Assert.Equal(count, actual.Count);
    }

    [Theory]
    [InlineData(3)]
    public void WhenGetAwaiterMethodIsCalled_ThenReturnListOfPeople(int count)
    {
        var actual = _personService.GetPeopleUsingGetAwaiter();

        Assert.Equal(count, actual.Count);
    }

    [Fact]
    public void WhenWaitMethodThrowsException_ThenThrowAggregateException()
    {
        Assert.Throws<AggregateException>(() => _personService.ExceptionHandlingUsingWaitMethod());
    }

    [Fact]
    public void WhenGetAwaiterMethodThrowsException_ThenThrowException()
    {
        Assert.Throws<InvalidOperationException>(() => _personService.ExceptionHandlingUsingGetAwaiterMethod());
    }

    [Fact]
    public void WhenRunSynchronouslyIsCalledOnAsyncMethodTask_ThenThrowInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _personService.GetPeopleUsingRunSynchronouslyOnAsyncMethod());
    }

    [Fact]
    public void WhenBlockingOnSingleThreadContext_ThenTaskDoesNotComplete()
    {
        // Ends after the 2-second timeout: the continuation stays queued on the context.
        var completed = _personService.WaitOnSingleThread(useTaskRun: false, TimeSpan.FromSeconds(2));

        Assert.False(completed);
    }

    [Fact]
    public void WhenBlockingThroughTaskRunOnSingleThreadContext_ThenTaskCompletes()
    {
        // Completes after about 1 second; the 5-second timeout is only a ceiling.
        var completed = _personService.WaitOnSingleThread(useTaskRun: true, TimeSpan.FromSeconds(5));

        Assert.True(completed);
    }
}