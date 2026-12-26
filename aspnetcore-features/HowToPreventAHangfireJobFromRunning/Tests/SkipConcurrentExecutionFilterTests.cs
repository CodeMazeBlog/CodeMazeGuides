namespace Tests;

public class SkipConcurrentExecutionFilterTests
{
    private readonly InMemoryStorage _storage = new();
    private readonly BackgroundJobClient _client;

    public SkipConcurrentExecutionFilterTests()
    {
        var filters = new JobFilterCollection
        {
            new SkipConcurrentExecutionFilter(NullLogger<SkipConcurrentExecutionFilter>.Instance)
        };

        _client = new BackgroundJobClient(_storage, filters);
    }

    [Fact]
    public void WhenJobIsEnqueued_ThenSecondJobIsNotCreated()
    {
        Assert.NotNull(EnqueueImport(1));
        Assert.Null(EnqueueImport(1));
    }

    [Fact]
    public void WhenArgumentsDiffer_ThenBothJobsAreCreated()
    {
        Assert.NotNull(EnqueueImport(1));
        Assert.NotNull(EnqueueImport(2));
    }

    [Fact]
    public void WhenJobWaitsForRetry_ThenSecondJobIsNotCreated()
    {
        var jobId = EnqueueImport(1);
        _client.ChangeState(jobId, new ScheduledState(TimeSpan.FromMinutes(1)));

        Assert.Null(EnqueueImport(1));
    }

    [Fact]
    public void WhenJobIsDeleted_ThenNextJobIsCreated()
    {
        var jobId = EnqueueImport(1);
        _client.Delete(jobId);

        Assert.NotNull(EnqueueImport(1));
    }

    [Fact]
    public void WhenJobFailsForGood_ThenNextJobIsCreated()
    {
        var jobId = EnqueueImport(1);
        _client.ChangeState(jobId, new FailedState(new InvalidOperationException()));

        Assert.NotNull(EnqueueImport(1));
    }

    [Fact]
    public void WhenFingerprintIsOlderThanOneHour_ThenNextJobIsCreated()
    {
        EnqueueImport(1);

        using var connection = _storage.GetConnection();
        connection.SetRangeInHash(
            Job.FromExpression<ImportJob>(job => job.Import(1)).GetFingerprintKey(),
            new Dictionary<string, string>
            {
                { "Timestamp", DateTimeOffset.UtcNow.AddHours(-2).ToString("o", CultureInfo.InvariantCulture) }
            });

        Assert.NotNull(EnqueueImport(1));
    }

    private string? EnqueueImport(int customerId) =>
        _client.Enqueue<ImportJob>(job => job.Import(customerId));

    public class ImportJob
    {
        [SkipConcurrentExecution]
        public void Import(int customerId)
        {
        }
    }
}
