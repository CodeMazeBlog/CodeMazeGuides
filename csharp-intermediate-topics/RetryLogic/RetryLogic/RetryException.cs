namespace RetryLogic;

public class RetryException : Exception
{
    public RetryException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
