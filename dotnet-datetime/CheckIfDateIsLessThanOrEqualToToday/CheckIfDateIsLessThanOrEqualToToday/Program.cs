using BenchmarkDotNet.Running;
using CheckIfDateIsLessThanOrEqualToToday;

DateOnly newYearsDay = new(2027, 1, 1);
DateTimeOffset now = new(2026, 12, 31, 23, 30, 0, TimeSpan.Zero);
string[] timeZoneIds = ["America/New_York", "UTC", "Asia/Tokyo"];

foreach (string timeZoneId in timeZoneIds)
{
    TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
    bool result = DateComparer.IsOnOrBeforeToday(newYearsDay, now, timeZone);

    Console.WriteLine($"{timeZoneId}: {result}");
}

BenchmarkRunner.Run<DateComparerBenchmark>();