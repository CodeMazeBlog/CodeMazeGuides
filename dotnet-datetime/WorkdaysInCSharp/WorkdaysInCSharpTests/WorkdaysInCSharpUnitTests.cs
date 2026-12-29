namespace WorkdaysInCSharpTests;

[TestClass]
public class WorkdaysInCSharpUnitTests
{
    private static readonly DateOnly _firstOfJanuary = new(2024, 1, 1);
    private static readonly DateOnly _fifteenthOfJanuary = new(2024, 1, 15);
    private static readonly HashSet<DateOnly> _christmasAndNewYear = [new(2028, 12, 25), new(2029, 1, 1)];

    [TestMethod]
    public void GivenTwoDates_WhenCalculateBusinessDaysInvoked_ThenVerifyAccurateNumberOfWeekdays()
    {
        Assert.AreEqual(10, WorkdaysInCSharpMethods.CalculateBusinessDays(_firstOfJanuary, _fifteenthOfJanuary));
        Assert.AreEqual(11, WorkdaysInCSharpMethods.CalculateBusinessDays(_firstOfJanuary, _fifteenthOfJanuary.AddDays(1)));
    }

    [TestMethod]
    public void GivenReversedOrSameDates_WhenBusinessDaysCalculated_ThenVerifyReturnsZero()
    {
        Assert.AreEqual(0, WorkdaysInCSharpMethods.CalculateBusinessDays(_fifteenthOfJanuary, _firstOfJanuary));
        Assert.AreEqual(0, WorkdaysInCSharpMethods.CalculateBusinessDays(_firstOfJanuary, _firstOfJanuary));
        Assert.AreEqual(0, WorkdaysInCSharpMethods.CalculateBusinessDaysByWeeks(_fifteenthOfJanuary, _firstOfJanuary));
        Assert.AreEqual(0, WorkdaysInCSharpMethods.CalculateBusinessDaysByWeeks(_firstOfJanuary, _firstOfJanuary));
    }

    [TestMethod]
    public void GivenEveryWeekdayAndLength_WhenCalculatedByWeeks_ThenVerifySameResultAsLoop()
    {
        for (var offset = 0; offset < 7; offset++)
        {
            var startDate = _firstOfJanuary.AddDays(offset);

            for (var length = 0; length <= 60; length++)
            {
                var endDate = startDate.AddDays(length);

                Assert.AreEqual(
                    WorkdaysInCSharpMethods.CalculateBusinessDays(startDate, endDate),
                    WorkdaysInCSharpMethods.CalculateBusinessDaysByWeeks(startDate, endDate));
            }
        }
    }

    [TestMethod]
    public void GivenTheExamplesOfTheExcelNetworkDaysPage_WhenEndDateIncluded_ThenVerifySameResults()
    {
        var startDate = new DateOnly(2012, 10, 1);
        var dayAfterEndDate = new DateOnly(2013, 3, 1).AddDays(1);
        HashSet<DateOnly> oneHoliday = [new(2012, 11, 22)];
        HashSet<DateOnly> threeHolidays = [new(2012, 11, 22), new(2012, 12, 4), new(2013, 1, 21)];

        Assert.AreEqual(110, WorkdaysInCSharpMethods.CalculateBusinessDays(startDate, dayAfterEndDate));
        Assert.AreEqual(109, WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(startDate, dayAfterEndDate, oneHoliday));
        Assert.AreEqual(107, WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(startDate, dayAfterEndDate, threeHolidays));
    }

    [TestMethod]
    [DataRow("2024-01-01", 10, "2024-01-15")]
    [DataRow("2024-01-15", -3, "2024-01-10")]
    [DataRow("2024-01-01", 0, "2024-01-01")]
    [DataRow("2024-01-05", 1, "2024-01-08")]
    [DataRow("2024-01-06", 1, "2024-01-08")]
    [DataRow("2024-01-07", 1, "2024-01-08")]
    public void GivenNumberOfDaysAndDate_WhenAddWorkDaysInvoked_ThenVerifyCorrectResults(string start, int workDays, string expected)
    {
        var actualDate = WorkdaysInCSharpMethods.AddWorkDays(ParseDate(start), workDays);

        Assert.AreEqual(ParseDate(expected), actualDate);
    }

    [TestMethod]
    public void GivenRangeAcrossNewYear_WhenHolidaysExcluded_ThenVerifyBothYearsCount()
    {
        var startDate = new DateOnly(2028, 12, 18);
        var endDate = new DateOnly(2029, 1, 8);

        Assert.AreEqual(15, WorkdaysInCSharpMethods.CalculateBusinessDays(startDate, endDate));
        Assert.AreEqual(13, WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(startDate, endDate, _christmasAndNewYear));
    }

    [TestMethod]
    public void GivenHolidays_WhenWorkDaysAdded_ThenVerifyHolidaysSkippedInBothDirections()
    {
        var startDate = new DateOnly(2028, 12, 18);
        var endDate = new DateOnly(2029, 1, 3);

        Assert.AreEqual(endDate, WorkdaysInCSharpMethods.AddWorkDaysExcludingHolidays(startDate, 10, _christmasAndNewYear));
        Assert.AreEqual(startDate, WorkdaysInCSharpMethods.AddWorkDaysExcludingHolidays(endDate, -10, _christmasAndNewYear));
    }

    [TestMethod]
    [DataRow("2027-12-25", "2027-12-24")]
    [DataRow("2027-07-04", "2027-07-05")]
    [DataRow("2028-12-25", "2028-12-25")]
    public void GivenHoliday_WhenGetObservedDateInvoked_ThenVerifyDayOff(string holiday, string expected)
    {
        Assert.AreEqual(ParseDate(expected), WorkdaysInCSharpMethods.GetObservedDate(ParseDate(holiday)));
    }

    [TestMethod]
    public void GivenHolidaysOnSaturday_WhenObservedDatesUsed_ThenVerifyDaysOffExcluded()
    {
        var startDate = new DateOnly(2027, 12, 20);
        var endDate = new DateOnly(2028, 1, 3);
        HashSet<DateOnly> holidays = [new(2027, 12, 25), new(2028, 1, 1)];
        var daysOff = holidays.Select(WorkdaysInCSharpMethods.GetObservedDate).ToHashSet();

        Assert.AreEqual(10, WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(startDate, endDate, holidays));
        Assert.AreEqual(8, WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(startDate, endDate, daysOff));
    }

    [TestMethod]
    public void GivenDates_WhenIsWorkDayInvoked_ThenVerifyAccurateResults()
    {
        Assert.IsTrue(WorkdaysInCSharpMethods.IsWorkDay(_firstOfJanuary));
        Assert.IsFalse(WorkdaysInCSharpMethods.IsWorkDay(new DateOnly(2024, 1, 6)));
        Assert.IsFalse(WorkdaysInCSharpMethods.IsWorkDay(new DateOnly(2024, 1, 7)));
    }

    private static DateOnly ParseDate(string date) =>
        DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
}
