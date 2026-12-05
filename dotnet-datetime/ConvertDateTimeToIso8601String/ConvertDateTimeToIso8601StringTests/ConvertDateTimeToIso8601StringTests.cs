using System.Globalization;
using ConvertDateTimeToIso8601String;
using Xunit;

namespace ConvertDateTimeToIso8601StringTests;

public class ConvertDateTimeToIso8601StringUnitTest
{
    private readonly DateTime _localTime = new(2022, 1, 13, 16, 25, 35, 125, DateTimeKind.Local);
    private readonly DateTime _utcTime = new(2022, 1, 13, 16, 25, 35, 125, DateTimeKind.Utc);

    // Local values print the offset of the machine that runs the tests, so the expected text is built from it.
    private static string LocalOffset(DateTime local)
    {
        var offset = TimeZoneInfo.Local.GetUtcOffset(local);
        var sign = offset < TimeSpan.Zero ? "-" : "+";

        return $"{sign}{offset.Duration():hh\\:mm}";
    }

    [Fact]
    public void GivenADateTime_WhenConvertedBySortableFormat_ThenVerifyIso8601Output()
    {
        Assert.Equal("2022-01-13T16:25:35", _localTime.ToString("s"));
        Assert.Equal("2022-01-13T16:25:35", _utcTime.ToString("s"));
    }

    [Fact]
    public void GivenADateTime_WhenConvertedByRoundTripFormat_ThenVerifyIso8601Output()
    {
        Assert.Equal($"2022-01-13T16:25:35.1250000{LocalOffset(_localTime)}", _localTime.ToString("o"));
        Assert.Equal("2022-01-13T16:25:35.1250000Z", _utcTime.ToString("o"));
    }

    [Fact]
    public void GivenADateTimeOffset_WhenConvertedByRoundTripFormat_ThenVerifyIso8601Output()
    {
        var offsetTime = new DateTimeOffset(2022, 1, 13, 16, 25, 35, 125, TimeSpan.FromHours(6));

        Assert.Equal("2022-01-13T16:25:35.1250000+06:00", offsetTime.ToString("o"));
        Assert.Equal("2022-01-13T10:25:35.1250000+00:00", offsetTime.ToUniversalTime().ToString("o"));
    }

    [Fact]
    public void GivenADateTime_WhenConvertedByToUniversalIso8601String_ThenVerifyIso8601Output()
    {
        var expectedLocal = new DateTime(2022, 1, 13, 16, 25, 35, DateTimeKind.Utc)
            - TimeZoneInfo.Local.GetUtcOffset(_localTime);

        Assert.Equal($"{expectedLocal:yyyy'-'MM'-'dd'T'HH':'mm':'ss}Z", _localTime.ToUniversalIso8601());
        Assert.Equal("2022-01-13T16:25:35Z", _utcTime.ToUniversalIso8601());
    }

    [Theory]
    [InlineData("yyyy-MM-dd", "2022-01-13")]
    [InlineData("yyyyMMdd", "20220113")]
    [InlineData("yyyy-MM", "2022-01")]
    [InlineData("THH:mm:ss.fff", "T16:25:35.125")]
    [InlineData("THH:mm:ss", "T16:25:35")]
    [InlineData("THH:mm", "T16:25")]
    [InlineData("THH", "T16")]
    [InlineData("THHmmss.fff", "T162535.125")]
    [InlineData("yyyyMMddTHHmm", "20220113T1625")]
    public void GivenADateTime_WhenConvertedByCustomFormats_ThenVerifyIso8601Output(string format, string expectedOutput)
    {
        Assert.Equal(expectedOutput, _localTime.ToString(format, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void GivenALocalDateTime_WhenConvertedByCustomFormatsWithOffset_ThenVerifyIso8601Output()
    {
        var offset = LocalOffset(_localTime);

        Assert.Equal($"2022-01-13T16:25:35{offset}", _localTime.ToString("yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture));
        Assert.Equal($"2022-01-13T16:25:35{offset}", _localTime.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture));
        Assert.Equal($"20220113T162535{offset[..3]}", _localTime.ToString("yyyyMMddTHHmmsszz", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void GivenAUtcDateTime_WhenFormattedWithZLiteral_ThenVerifyIso8601Output()
    {
        Assert.Equal("2022-01-13T16:25Z", _utcTime.ToString("yyyy-MM-ddTHH:mmZ", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void GivenADateTime_WhenConvertedByTimeZoneLiteral_ThenVerifyIso8601Output()
    {
        var format = "yyyy-MM-ddTHH:mm:ssK";
        var unspecified = new DateTime(2022, 1, 13, 16, 25, 30, DateTimeKind.Unspecified);
        var utc = new DateTime(2022, 1, 13, 16, 25, 30, DateTimeKind.Utc);
        var local = new DateTime(2022, 1, 13, 16, 25, 30, DateTimeKind.Local);
        var offset = LocalOffset(local);

        Assert.Equal("2022-01-13T16:25:30", unspecified.ToString(format, CultureInfo.InvariantCulture));
        Assert.Equal("2022-01-13T16:25:30Z", utc.ToString(format, CultureInfo.InvariantCulture));
        Assert.Equal($"2022-01-13T16:25:30{offset}", local.ToString(format, CultureInfo.InvariantCulture));
        Assert.Equal($"2022-01-13T16:25:30{offset[..3]}", local.ToString("yyyy-MM-ddTHH:mm:sszz", CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    public void GivenANonInvariantCulture_WhenFormattedWithInvariantCulture_ThenVerifyIso8601Output(string cultureName)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(cultureName);

            Assert.Equal("2022-01-13T16:25:35", _utcTime.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
            Assert.NotEqual("2022-01-13T16:25:35", _utcTime.ToString("yyyy-MM-ddTHH:mm:ss"));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void GivenADateTime_WhenConvertedByToIso8601WeekDateString_ThenVerifyIso8601Output()
    {
        Assert.Equal("2022-W02", _localTime.ToShortIso8601WeekDateString());
        Assert.Equal("2022W02", _localTime.ToShortIso8601WeekDateString(useSeparator: false));

        Assert.Equal("2022-W02-4", _localTime.ToExtendedIso8601WeekDateString());
        Assert.Equal("2022W024", _localTime.ToExtendedIso8601WeekDateString(useSeparator: false));
    }

    [Theory]
    [InlineData(2021, 1, 1, "2020-W53-5")]
    [InlineData(2022, 1, 2, "2021-W52-7")]
    [InlineData(2024, 12, 30, "2025-W01-1")]
    public void GivenADateNearTheTurnOfTheYear_WhenConvertedToWeekDate_ThenUseTheIsoWeekYear(int year, int month, int day, string expected)
    {
        Assert.Equal(expected, new DateTime(year, month, day).ToExtendedIso8601WeekDateString());
    }

    [Fact]
    public void GivenADateTime_WhenConvertedByToIso8601OrdinalDateString_ThenVerifyIso8601Output()
    {
        Assert.Equal("2022-013", _localTime.ToIso8601OrdinalDateString());
        Assert.Equal("2022013", _localTime.ToIso8601OrdinalDateString(useSeparator: false));
    }
}
