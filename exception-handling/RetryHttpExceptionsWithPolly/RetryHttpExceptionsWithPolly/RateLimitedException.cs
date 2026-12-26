namespace RetryHttpExceptionsWithPolly;

public class RateLimitedException(TimeSpan? retryAfter) : Exception("The server is rate limiting us.")
{
    public TimeSpan? RetryAfter { get; } = retryAfter;
}
