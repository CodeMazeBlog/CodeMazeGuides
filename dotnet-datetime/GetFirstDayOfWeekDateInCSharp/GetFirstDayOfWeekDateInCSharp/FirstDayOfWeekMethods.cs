using System;
using System.Globalization;

namespace GetFirstDayOfWeekDateInCSharp;

public static class FirstDayOfWeekMethods
{
    private static readonly Calendar _gregorianCalendar = new GregorianCalendar();

    public static DateTime FirstDateOfWeekISO8601(int year, int weekNumber)
    {
        var firstOfJan = new DateTime(year, 1, 1);
        var daysOffset = DayOfWeek.Thursday - firstOfJan.DayOfWeek;

        var thursdayNearNewYear = firstOfJan.AddDays(daysOffset);
        var weekOfThursday = _gregorianCalendar.GetWeekOfYear(thursdayNearNewYear,
            CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        if (weekOfThursday == 1)
        {
            weekNumber -= 1;
        }

        return thursdayNearNewYear.AddDays(weekNumber * 7 - 3);
    }

    public static DateTime FirstDateOfWeek(int year, int weekNumber,
        CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
    {
        var firstOfJan = new DateTime(year, 1, 1);
        var daysIntoWeek = (firstOfJan.DayOfWeek - firstDayOfWeek + 7) % 7;
        var startOfWeek = firstOfJan.AddDays(-daysIntoWeek);

        if (_gregorianCalendar.GetWeekOfYear(firstOfJan, rule, firstDayOfWeek) != 1)
        {
            startOfWeek = startOfWeek.AddDays(7);
        }

        return startOfWeek.AddDays((weekNumber - 1) * 7);
    }
}
