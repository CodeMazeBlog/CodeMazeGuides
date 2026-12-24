using System.Globalization;

namespace Tests;

public class CalendarTests
{
    [Fact]
    public void WhenUsingCalendar_ThenGetsDaysInMonth()
    {
        var calendar = new GregorianCalendar();
        var daysInJanuary = calendar.GetDaysInMonth(2023, 1);

        Assert.Equal(31, daysInJanuary);
    }

    [Fact]
    public void WhenDateTimeHasCalendar_ThenTheInternalRepresentationIsInGregorianCalendar()
    {
        var calendar = new HijriCalendar();
        var dateTime = new DateTime(1444, 4, 2, calendar);

        Assert.Equal(27, dateTime.Day);
        Assert.Equal(10, dateTime.Month);
        Assert.Equal(2022, dateTime.Year);
    }

    [Fact]
    public void WhenAskingTheCalendar_ThenGetsHijriDateBack()
    {
        var calendar = new HijriCalendar();
        var dateTime = new DateTime(1444, 4, 2, calendar);

        Assert.Equal(2, calendar.GetDayOfMonth(dateTime));
        Assert.Equal(4, calendar.GetMonth(dateTime));
        Assert.Equal(1444, calendar.GetYear(dateTime));
    }

    [Fact]
    public void WhenChineseYearHasLeapMonth_ThenMonthNumbersGoToThirteen()
    {
        var calendar = new ChineseLunisolarCalendar();

        Assert.Equal(13, calendar.GetMonthsInYear(2023));
        Assert.Equal(3, calendar.GetLeapMonth(2023));
        Assert.Equal(6, calendar.GetMonth(new DateTime(2023, 6, 18)));
    }

    [Fact]
    public void WhenUsingCultureInfo_ThenGetsCalendar()
    {
        var usCulture = new CultureInfo("en-US");
        var usCalendar = usCulture.Calendar;

        var daysInMonth = usCalendar.GetDaysInMonth(2023, 3);

        Assert.Equal(31, daysInMonth);
    }

    [Fact]
    public void WhenUsingCultureInfo_ThenGetOptionalCalendars()
    {
        var cultureInfo = new CultureInfo("ar-SA");
        var optionalCalendars = cultureInfo.OptionalCalendars;

        Assert.Contains(optionalCalendars, calendar => calendar is UmAlQuraCalendar);
        Assert.Contains(optionalCalendars, calendar => calendar is GregorianCalendar);
        Assert.Contains(optionalCalendars, calendar => calendar is HijriCalendar);
    }

    [Fact]
    public void WhenUsingCultureInfo_ThenPrintCorrectFormat()
    {
        CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
        var date = new DateTime(2023, 6, 18, 14, 0, 0);

        var formattedDate = date.ToString("f");

        Assert.Equal("dimanche 18 juin 2023 14:00", formattedDate);
    }

    [Fact]
    public void WhenChangingTheCultureCalendar_ThenFormatsWithTheNewCalendar()
    {
        var culture = new CultureInfo("ar-SA");
        var date = new DateTime(2023, 6, 18);

        culture.DateTimeFormat.Calendar = new UmAlQuraCalendar();

        Assert.Equal("1444-11-29", date.ToString("yyyy-MM-dd", culture));

        culture.DateTimeFormat.Calendar = new GregorianCalendar();

        Assert.Equal("2023-06-18", date.ToString("yyyy-MM-dd", culture));
    }

    [Fact]
    public void WhenCalendarIsNotOptionalForTheCulture_ThenThrows()
    {
        var culture = new CultureInfo("fr-FR");

        Assert.Throws<ArgumentOutOfRangeException>(
            () => culture.DateTimeFormat.Calendar = new HijriCalendar());
    }

    [Fact]
    public void WhenDateIsOutsideTheCalendarRange_ThenThrows()
    {
        var culture = new CultureInfo("ar-SA");
        culture.DateTimeFormat.Calendar = new UmAlQuraCalendar();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => DateTime.MinValue.ToString("yyyy-MM-dd", culture));
    }

    [Fact]
    public void WhenUsingSaudiCultureInfoWithFrenchFormatProvider_ThenPrintFrenchFormat()
    {
        CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
        var date = new DateTime(2023, 6, 18, 14, 0, 0);

        var formattedDate = date.ToString("f", new CultureInfo("fr-FR"));

        Assert.Equal("dimanche 18 juin 2023 14:00", formattedDate);
    }

    [Theory]
    [InlineData("en-US", "2023-06-18")]
    [InlineData("th-TH", "2566-06-18")]
    [InlineData("fa-IR", "1402-03-28")]
    public void WhenUsingIsoLikeFormat_ThenTheYearFollowsTheCultureCalendar(string name, string expected)
    {
        var date = new DateTime(2023, 6, 18);

        Assert.Equal(expected, date.ToString("yyyy-MM-dd", new CultureInfo(name)));
        Assert.Equal("2023-06-18", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void WhenUsingCultureInfo_CanCompareDates()
    {
        var usCulture = new CultureInfo("en-US");

        var usDate = new DateTime(2023, 3, 21, usCulture.Calendar);
        var saudiDate = new DateTime(1444, 8, 10, new UmAlQuraCalendar());

        Assert.True(usDate > saudiDate);
        Assert.Equal(new DateTime(2023, 3, 2), saudiDate);
    }

    [Fact]
    public void WhenComparingHijriAndUmAlQura_ThenMostDaysOf2023Differ()
    {
        var hijri = new HijriCalendar { HijriAdjustment = 0 };
        var umAlQura = new UmAlQuraCalendar();

        var differentDays = Enumerable.Range(0, 365)
            .Select(offset => new DateTime(2023, 1, 1).AddDays(offset))
            .Count(date => hijri.GetDayOfMonth(date) != umAlQura.GetDayOfMonth(date));

        Assert.Equal(249, differentDays);
    }

    [Fact]
    public void WhenParsingGregorianDateWithThaiCulture_ThenGetsTheWrongYear()
    {
        var culture = new CultureInfo("th-TH");
        var date = DateTime.ParseExact("2023-06-18", "yyyy-MM-dd", culture);

        Assert.Equal(new DateTime(1480, 6, 18), date);
    }

    [Fact]
    public void WhenCultureIsReadOnly_ThenTheCalendarCannotBeChanged()
    {
        var culture = CultureInfo.GetCultureInfo("ar-SA");

        Assert.Throws<InvalidOperationException>(
            () => culture.DateTimeFormat.Calendar = new GregorianCalendar());
    }
}
