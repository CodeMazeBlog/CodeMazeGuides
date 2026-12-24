namespace RetryLogic;

public static class Executor
{
    public static void Execute(Action action, int numberOfRetries)
    {
        var tries = 0;
        Exception? lastException = null;

        while (tries <= numberOfRetries)
        {
            try
            {
                action();
                return;
            }
            catch (Exception exception)
            {
                lastException = exception;
                tries++;
            }
        }

        throw new RetryException($"Error after {tries} tries", lastException);
    }

    public static TResult Execute<TResult>(Func<TResult> func, int numberOfRetries)
    {
        var tries = 0;
        Exception? lastException = null;

        while (tries <= numberOfRetries)
        {
            try
            {
                return func();
            }
            catch (Exception exception)
            {
                lastException = exception;
                tries++;
            }
        }

        throw new RetryException($"Error after {tries} tries", lastException);
    }

    public static void Execute(
        Action action, int numberOfRetries, Func<Exception, bool> isTransient)
    {
        var tries = 0;
        Exception? lastException = null;

        while (tries <= numberOfRetries)
        {
            try
            {
                action();
                return;
            }
            catch (Exception exception) when (isTransient(exception))
            {
                lastException = exception;
                tries++;
            }
        }

        throw new RetryException($"Error after {tries} tries", lastException);
    }

    public static async Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        int numberOfRetries,
        TimeSpan firstDelay,
        Func<Exception, bool> isTransient,
        CancellationToken cancellationToken = default)
    {
        var tries = 0;

        while (true)
        {
            try
            {
                return await operation(cancellationToken);
            }
            catch (Exception exception) when (isTransient(exception))
            {
                tries++;

                if (tries > numberOfRetries)
                    throw new RetryException($"Error after {tries} tries", exception);
            }

            var delay = firstDelay * Math.Pow(2, tries - 1);
            var jitter = delay * (Random.Shared.NextDouble() * 0.25);

            await Task.Delay(delay + jitter, cancellationToken);
        }
    }
}
