namespace CompanyEmployees.Tests;

// Identity reads the time of a lockout from the registered TimeProvider.
public class TestClock : TimeProvider
{
    public TimeSpan Offset { get; set; }

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + Offset;
}
