namespace GetQuarterFromGivenDateTests;

[TestClass]
public class GetQuarterFromDateUnitTests
{
    [TestMethod]
    public void GivenADateInLeapYear_WhenQuarterEvaluated_ThenVerifyCorrectResults()
    {
        var leapYearDate = new DateTime(2024, 2, 29);
        var quarterLeapYear = CalculateQuarterMethods.CalculateQuarter(leapYearDate);
        var nonLeapYearDate = new DateTime(2023, 2, 28);
        var quarterNonLeapYear = CalculateQuarterMethods.CalculateQuarter(nonLeapYearDate);

        Assert.AreEqual(quarterLeapYear, quarterNonLeapYear);
    }

    [TestMethod]
    public void GivenEveryDayOfALeapYear_WhenEachTechniqueInvoked_ThenAllReturnTheSameQuarter()
    {
        int[] expectedByMonth = [1, 1, 1, 2, 2, 2, 3, 3, 3, 4, 4, 4];

        for (var date = new DateTime(2024, 1, 1); date.Year == 2024; date = date.AddDays(1))
        {
            var expected = expectedByMonth[date.Month - 1];

            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarter(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarter(DateOnly.FromDateTime(date)));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingCeiling(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingSelection(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingSwitch(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingArrayLookUp(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingLinq(date));
            Assert.AreEqual(expected, CalculateQuarterMethods.CalculateQuarterUsingDatePart(date));
        }
    }

    [TestMethod]
    public void GivenADate_WhenQuarterRangeEvaluated_ThenVerifyCorrectDatesReturned()
    {
        var inputDate = new DateTime(2023, 12, 15);
        var expectedStartDate = new DateTime(2023, 10, 1);
        var expectedEndDate = new DateTime(2023, 12, 31);

        var actualDateRange = CalculateQuarterMethods.CalculateQuarterDates(inputDate);

        Assert.AreEqual(expectedStartDate, actualDateRange.StartQuarterDate);
        Assert.AreEqual(expectedEndDate, actualDateRange.EndQuarterDate);
    }

    [TestMethod]
    public void GivenAFiscalYearFromApril_WhenFiscalQuarterEvaluated_ThenEveryMonthIsCorrect()
    {
        int[] expectedByMonth = [4, 4, 4, 1, 1, 1, 2, 2, 2, 3, 3, 3];

        for (var month = 1; month <= 12; month++)
        {
            var actualQuarter = CalculateQuarterMethods.CalculateFiscalQuarter(new DateTime(2023, month, 1));

            Assert.AreEqual(expectedByMonth[month - 1], actualQuarter);
        }
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(6)]
    [DataRow(28)]
    public void GivenEveryFiscalStartMonth_WhenFiscalQuarterOffsetEvaluated_ThenEveryDayIsCorrect(int startDay)
    {
        for (var startMonth = 1; startMonth <= 12; startMonth++)
        {
            var fiscalYearStart = new DateTime(2023, startMonth, startDay);
            var nextFiscalYearStart = fiscalYearStart.AddYears(1);

            for (var date = fiscalYearStart; date < nextFiscalYearStart; date = date.AddDays(1))
            {
                var expectedQuarter = 1;
                while (date >= fiscalYearStart.AddMonths(expectedQuarter * 3))
                {
                    expectedQuarter++;
                }

                var actualQuarter = CalculateQuarterMethods.CalculateFiscalQuarterOffset(date, fiscalYearStart);

                Assert.AreEqual(expectedQuarter, actualQuarter, $"{date:yyyy-MM-dd}, start {fiscalYearStart:MM-dd}");
            }
        }
    }
}