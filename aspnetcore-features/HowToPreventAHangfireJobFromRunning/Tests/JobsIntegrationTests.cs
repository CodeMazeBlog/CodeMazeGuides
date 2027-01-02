namespace Tests;

public class JobsIntegrationTests : IClassFixture<ApiApplicationFactory>
{
    private readonly ApiApplicationFactory _factory;
    private readonly HttpClient _client;

    public JobsIntegrationTests(ApiApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task WhenJobsAreCreatedTwice_ThenOnlyOneInstanceOfEachJobRuns()
    {
        await PostAsync("create-job-2");
        await PostAsync("create-job-2");
        await WaitForAsync(async () => await GetProcessingAsync() == 1 && StartedCount("RunJob2Async") == 1);

        // The second job is skipped, so it never reaches a worker
        Assert.Contains(_factory.Logs, log => log.EndsWith("Job 'RunJob2Async' is already running, skipping..."));

        await PostAsync("create-job-1");
        await PostAsync("create-job-1");
        await WaitForAsync(async () => await GetProcessingAsync() == 3 && StartedCount("RunJob1Async") == 1);

        // Both executions of the first job count as processing, but one of them only waits for the lock
        Assert.Equal(3, await GetProcessingAsync());
        Assert.Equal(1, StartedCount("RunJob1Async"));
        Assert.Equal(1, StartedCount("RunJob2Async"));
    }

    private int StartedCount(string jobName) =>
        _factory.Logs.Count(log => log.Contains($"Starting job '{jobName}'"));

    private async Task PostAsync(string endpoint)
    {
        var response = await _client.PostAsync($"api/jobs/{endpoint}", null);
        response.EnsureSuccessStatusCode();
    }

    private async Task<long> GetProcessingAsync()
    {
        var statistics = await _client.GetFromJsonAsync<StatisticsDto>("api/jobs/statistics");

        return statistics!.Processing;
    }

    private static async Task WaitForAsync(Func<Task<bool>> condition)
    {
        for (var attempt = 0; attempt < 50 && !await condition(); attempt++)
        {
            await Task.Delay(100);
        }
    }
}
