using WorkdaysInCSharp;

var startDate = new DateOnly(2024, 1, 1);
var endDate = new DateOnly(2024, 1, 15);

Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDays(startDate, endDate));
Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDays(startDate, endDate.AddDays(1)));
Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDaysByWeeks(startDate, endDate));

var dueDate = WorkdaysInCSharpMethods.AddWorkDays(startDate, 10);
var reminderDate = WorkdaysInCSharpMethods.AddWorkDays(dueDate, -3);

Console.WriteLine(dueDate.ToString("O"));
Console.WriteLine(reminderDate.ToString("O"));

var projectStart = new DateOnly(2028, 12, 18);
var projectEnd = new DateOnly(2029, 1, 8);
HashSet<DateOnly> holidays = [new(2028, 12, 25), new(2029, 1, 1)];

Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDays(projectStart, projectEnd));
Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(projectStart, projectEnd, holidays));

using var httpClient = new HttpClient();
var holidayService = new HolidayService(httpClient);

try
{
    var usHolidays = await holidayService.GetHolidaysAsync(projectStart.Year, projectEnd.Year, "US");

    Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(projectStart, projectEnd, usHolidays));

    var vacationStart = new DateOnly(2027, 12, 20);
    var vacationEnd = new DateOnly(2028, 1, 3);

    var listedHolidays = await holidayService.GetHolidaysAsync(vacationStart.Year, vacationEnd.Year, "US");
    var daysOff = listedHolidays.Select(WorkdaysInCSharpMethods.GetObservedDate).ToHashSet();

    Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(vacationStart, vacationEnd, listedHolidays));
    Console.WriteLine(WorkdaysInCSharpMethods.CalculateBusinessDaysExcludingHolidays(vacationStart, vacationEnd, daysOff));

    var deliveryDate = WorkdaysInCSharpMethods.AddWorkDaysExcludingHolidays(projectStart, 10, usHolidays);

    Console.WriteLine(deliveryDate.ToString("O"));
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"The holiday API is not available: {ex.Message}");
}
