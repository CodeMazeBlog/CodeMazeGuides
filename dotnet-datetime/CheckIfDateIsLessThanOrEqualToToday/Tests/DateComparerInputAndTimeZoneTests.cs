namespace Tests;

public class DateComparerInputAndTimeZoneTests
{
    [Theory]
    [InlineData("31/12/2024")]
    [InlineData("2024-01-01")]
    [InlineData("not a date")]
    public void WhenDateStringIsInvalid_ThenConstructorThrows(string dateString)
    {
        Assert.Throws<ArgumentException>(() => new DateComparer(dateString));
    }

    [Theory]
    [InlineData("America/New_York", false)]
    [InlineData("UTC", false)]
    [InlineData("Asia/Tokyo", true)]
    public void WhenIsOnOrBeforeTodayIsCalledNearMidnight_ThenTimeZoneDecides(
        string timeZoneId, bool expected)
    {
        DateOnly newYearsDay = new(2027, 1, 1);
        DateTimeOffset now = new(2026, 12, 31, 23, 30, 0, TimeSpan.Zero);
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        bool result = DateComparer.IsOnOrBeforeToday(newYearsDay, now, timeZone);

        Assert.Equal(expected, result);
    }
}