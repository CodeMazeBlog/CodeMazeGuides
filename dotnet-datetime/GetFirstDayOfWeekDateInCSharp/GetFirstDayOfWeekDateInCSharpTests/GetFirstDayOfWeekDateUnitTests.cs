using System.Globalization;
using GetFirstDayOfWeekDateInCSharp;

namespace GetFirstDayOfWeekDateInCSharpTests;

[TestClass]
public class GetFirstDayOfWeekDateUnitTests
{
    [TestMethod]
    public void GivenTheYearAndWeek_WhenFirstDateOfWeekCalculated_ThenVerifyTheCorrectDateReturned()
    {
        var year = 2020;
        var week = 1;
        var expectedDate = new DateTime(2019, 12, 30);

        var actualDate = FirstDayOfWeekMethods.FirstDateOfWeekISO8601(year, week);

        Assert.AreEqual(expectedDate, actualDate);
    }

    [TestMethod]
    public void GivenEveryIsoWeek_WhenFirstDateOfWeekCalculated_ThenResultMatchesISOWeek()
    {
        for (var year = 1900; year <= 2100; year++)
        {
            for (var week = 1; week <= ISOWeek.GetWeeksInYear(year); week++)
            {
                var expectedDate = ISOWeek.ToDateTime(year, week, DayOfWeek.Monday);

                Assert.AreEqual(expectedDate, FirstDayOfWeekMethods.FirstDateOfWeekISO8601(year, week));
                Assert.AreEqual(expectedDate, FirstDayOfWeekMethods.FirstDateOfWeek(year, week,
                    CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday));
            }
        }
    }

    [TestMethod]
    [DataRow(2020, 53)]
    [DataRow(2021, 52)]
    [DataRow(2026, 53)]
    public void GivenTheYear_WhenWeeksCounted_ThenLongYearsHave53Weeks(int year, int expectedWeeks)
    {
        Assert.AreEqual(expectedWeeks, ISOWeek.GetWeeksInYear(year));
    }

    [TestMethod]
    public void GivenAWeekTheYearDoesNotHave_WhenConverted_ThenFirstWeekOfNextYearReturned()
    {
        var missingWeek = ISOWeek.ToDateTime(2021, 53, DayOfWeek.Monday);

        Assert.AreEqual(ISOWeek.ToDateTime(2022, 1, DayOfWeek.Monday), missingWeek);
    }

    [TestMethod]
    [DataRow(CalendarWeekRule.FirstDay, 1, "2019-12-29")]
    [DataRow(CalendarWeekRule.FirstDay, 2, "2020-01-05")]
    [DataRow(CalendarWeekRule.FirstFullWeek, 1, "2020-01-05")]
    [DataRow(CalendarWeekRule.FirstFourDayWeek, 1, "2019-12-29")]
    public void GivenSundayWeeks_WhenFirstDateOfWeekCalculated_ThenRuleDecidesTheFirstWeek(
        CalendarWeekRule rule, int week, string expectedDate)
    {
        var actualDate = FirstDayOfWeekMethods.FirstDateOfWeek(2020, week, rule, DayOfWeek.Sunday);

        Assert.AreEqual(expectedDate, actualDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }
}
