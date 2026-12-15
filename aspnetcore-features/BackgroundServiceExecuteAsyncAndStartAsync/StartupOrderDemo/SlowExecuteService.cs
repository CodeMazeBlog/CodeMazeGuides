using Microsoft.Extensions.Hosting;

public class SlowExecuteService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Clock.Log("ExecuteAsync: blocking work starts");
        Thread.Sleep(2000);
        Clock.Log("ExecuteAsync: blocking work ends");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
