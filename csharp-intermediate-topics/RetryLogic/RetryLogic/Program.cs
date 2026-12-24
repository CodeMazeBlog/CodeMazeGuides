using Polly;
using Polly.Retry;
using RetryLogic;

Console.WriteLine("Retry Logic using Action");
try
{
    Executor.Execute(Simulation.FirstSimulationMethod, 3);
}
catch (RetryException exception)
{
    Console.WriteLine(exception.Message);
    Console.WriteLine(exception.InnerException?.Message);
}

Console.WriteLine();

Console.WriteLine("Retry Logic using Func");
try
{
    var result = Executor.Execute(Simulation.SecondSimulationMethod, 3);
    Console.WriteLine($"Result: {result}");
}
catch (RetryException exception)
{
    Console.WriteLine(exception.Message);
}

Console.WriteLine();

Console.WriteLine("Retry Logic using an exception filter");
try
{
    Executor.Execute(
        Simulation.FirstSimulationMethod, 3, exception => exception is TimeoutException);
}
catch (FormatException exception)
{
    Console.WriteLine(exception.Message);
}
catch (RetryException exception)
{
    Console.WriteLine(exception.Message);
}

Console.WriteLine();

Console.WriteLine("Retry Logic using exponential backoff");
using var source = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var calls = 0;

var message = await Executor.ExecuteAsync(
    async token =>
    {
        calls++;
        Console.WriteLine($"Try {calls}");
        await Task.Delay(50, token);

        if (calls < 3)
            throw new TimeoutException("The service didn't answer");

        return "Connected";
    },
    numberOfRetries: 3,
    firstDelay: TimeSpan.FromMilliseconds(200),
    isTransient: exception => exception is TimeoutException,
    source.Token);

Console.WriteLine(message);

Console.WriteLine();

Console.WriteLine("Retry Logic using Polly and Action");
var pipeline = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        ShouldHandle = new PredicateBuilder().Handle<TimeoutException>(),
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromMilliseconds(200),
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true
    })
    .Build();

try
{
    pipeline.Execute(Simulation.FirstSimulationMethod);
}
catch (Exception exception) when (exception is TimeoutException or FormatException)
{
    Console.WriteLine(exception.Message);
}

Console.WriteLine();

Console.WriteLine("Retry Logic using Polly and Func");
try
{
    var resultPolly = pipeline.Execute(Simulation.SecondSimulationMethod);
    Console.WriteLine($"Result: {resultPolly}");
}
catch (Exception exception) when (exception is TimeoutException or FormatException)
{
    Console.WriteLine(exception.Message);
}
