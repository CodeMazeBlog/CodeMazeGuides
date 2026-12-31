using System.Net.Http.Json;

namespace WorkdaysInCSharp;

public record PublicHoliday(DateOnly Date, string Name, bool NationalHoliday, string[] HolidayTypes);

public class HolidayService(HttpClient httpClient)
{
    public async Task<HashSet<DateOnly>> GetHolidaysAsync(int firstYear, int lastYear, string countryCode)
    {
        var holidayDates = new HashSet<DateOnly>();

        for (var year = firstYear; year <= lastYear; year++)
        {
            var url = $"https://nagerholidays.com/api/v4/Holidays/{countryCode}/{year}";
            var holidays = await httpClient.GetFromJsonAsync<PublicHoliday[]>(url) ?? [];

            foreach (var holiday in holidays)
            {
                if (holiday.NationalHoliday && holiday.HolidayTypes.Contains("Public"))
                {
                    holidayDates.Add(holiday.Date);
                }
            }
        }

        return holidayDates;
    }
}
