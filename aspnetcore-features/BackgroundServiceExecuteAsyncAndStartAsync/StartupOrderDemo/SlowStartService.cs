using Microsoft.Extensions.Hosting;

public class SlowStartService : BackgroundService
{
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        Clock.Log("StartAsync: setup starts");
        await Task.Delay(1000, cancellationToken);
        Clock.Log("StartAsync: setup ends");

        await base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
}
