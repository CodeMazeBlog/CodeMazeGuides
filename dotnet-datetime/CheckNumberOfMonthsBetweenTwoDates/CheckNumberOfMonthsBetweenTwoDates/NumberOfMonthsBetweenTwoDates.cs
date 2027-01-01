namespace CheckNumberOfMonthsBetweenTwoDates;

public static class NumberOfMonthsBetweenTwoDates
{
    public static int CalculateSubscriptionDuration(DateOnly subscriptionStart, DateOnly endDate)
    {
        if (subscriptionStart > endDate)
        {
            throw new ArgumentOutOfRangeException(nameof(subscriptionStart),
                "The subscription start date must not be after the end date.");
        }

        var dayAfterEnd = endDate.AddDays(1);

        int months = (dayAfterEnd.Year - subscriptionStart.Year) * 12 + dayAfterEnd.Month - subscriptionStart.Month;

        if (subscriptionStart.AddMonths(months) > dayAfterEnd)
        {
            months--;
        }

        return months;
    }

    public static double CalculateCourseDuration(DateTime courseStart, DateTime endDate)
    {
        var courseStartUtc = courseStart.ToUniversalTime();
        var endDateUtc = endDate.ToUniversalTime();

        if (courseStartUtc > endDateUtc)
        {
            throw new ArgumentOutOfRangeException(nameof(courseStart),
                "The course start date must not be after the end date.");
        }

        double totalDays = (endDateUtc - courseStartUtc).TotalDays;

        return totalDays / (365.2425 / 12);
    }

    public static (int Years, int Months, int Days) CalculateDetailedDuration(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentOutOfRangeException(nameof(startDate),
                "The start date must not be after the end date.");
        }

        int months = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

        if (startDate.AddMonths(months) > endDate)
        {
            months--;
        }

        int days = endDate.DayNumber - startDate.AddMonths(months).DayNumber;

        return (months / 12, months % 12, days);
    }
}