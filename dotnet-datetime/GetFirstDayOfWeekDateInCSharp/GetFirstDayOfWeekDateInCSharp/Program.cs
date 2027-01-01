using System.Globalization;
using GetFirstDayOfWeekDateInCSharp;

var firstDay = ISOWeek.ToDateTime(2020, 1, DayOfWeek.Monday);
Console.WriteLine(firstDay.ToString("yyyy-MM-dd"));

Console.WriteLine(ISOWeek.GetWeeksInYear(2020));
Console.WriteLine(ISOWeek.GetWeeksInYear(2021));

var missingWeek = ISOWeek.ToDateTime(2021, 53, DayOfWeek.Monday);
Console.WriteLine(missingWeek.ToString("yyyy-MM-dd"));

var result = FirstDayOfWeekMethods.FirstDateOfWeekISO8601(2020, 1);
Console.WriteLine(result.ToString("yyyy-MM-dd"));

var firstWeek = FirstDayOfWeekMethods.FirstDateOfWeek(2020, 1,
    CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
var secondWeek = FirstDayOfWeekMethods.FirstDateOfWeek(2020, 2,
    CalendarWeekRule.FirstDay, DayOfWeek.Sunday);

Console.WriteLine(firstWeek.ToString("yyyy-MM-dd"));
Console.WriteLine(secondWeek.ToString("yyyy-MM-dd"));
