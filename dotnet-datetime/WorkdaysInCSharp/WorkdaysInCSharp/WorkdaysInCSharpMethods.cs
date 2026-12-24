namespace WorkdaysInCSharp;

public static class WorkdaysInCSharpMethods
{
    public static int CalculateBusinessDays(DateOnly startDate, DateOnly endDate)
    {
        var weekdays = 0;

        for (var currentDate = startDate; currentDate < endDate; currentDate = currentDate.AddDays(1))
        {
            if (IsWorkDay(currentDate))
            {
                weekdays++;
            }
        }

        return weekdays;
    }

    public static bool IsWorkDay(DateOnly date)
    {
        return date.DayOfWeek is not DayOfWeek.Saturday
            and not DayOfWeek.Sunday;
    }

    public static int CalculateBusinessDaysByWeeks(DateOnly startDate, DateOnly endDate)
    {
        if (endDate <= startDate)
        {
            return 0;
        }

        var wholeWeeks = (endDate.DayNumber - startDate.DayNumber) / 7;
        var remainderStart = startDate.AddDays(wholeWeeks * 7);

        return wholeWeeks * 5 + CalculateBusinessDays(remainderStart, endDate);
    }

    public static DateOnly AddWorkDays(DateOnly startDate, int workDays)
    {
        var endDate = startDate;
        var step = workDays < 0 ? -1 : 1;

        while (workDays != 0)
        {
            endDate = endDate.AddDays(step);

            if (IsWorkDay(endDate))
            {
                workDays -= step;
            }
        }

        return endDate;
    }

    public static int CalculateBusinessDaysExcludingHolidays(DateOnly startDate, DateOnly endDate,
        IReadOnlySet<DateOnly> holidays)
    {
        var weekdays = 0;

        for (var currentDate = startDate; currentDate < endDate; currentDate = currentDate.AddDays(1))
        {
            if (IsWorkDay(currentDate) && !holidays.Contains(currentDate))
            {
                weekdays++;
            }
        }

        return weekdays;
    }

    public static DateOnly GetObservedDate(DateOnly holiday)
    {
        return holiday.DayOfWeek switch
        {
            DayOfWeek.Saturday => holiday.AddDays(-1),
            DayOfWeek.Sunday => holiday.AddDays(1),
            _ => holiday
        };
    }

    public static DateOnly AddWorkDaysExcludingHolidays(DateOnly startDate, int workDays,
        IReadOnlySet<DateOnly> holidays)
    {
        var endDate = startDate;
        var step = workDays < 0 ? -1 : 1;

        while (workDays != 0)
        {
            endDate = endDate.AddDays(step);

            if (IsWorkDay(endDate) && !holidays.Contains(endDate))
            {
                workDays -= step;
            }
        }

        return endDate;
    }
}
