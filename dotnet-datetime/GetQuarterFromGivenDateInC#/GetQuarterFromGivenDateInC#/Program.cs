using GetQuarterFromGivenDateInCSharp;

var orderPlaced = new DateTimeOffset(2026, 3, 31, 23, 30, 0, TimeSpan.FromHours(-4));

Console.WriteLine($"Local time: Q{CalculateQuarterMethods.CalculateQuarter(orderPlaced.DateTime)}");
Console.WriteLine($"UTC:        Q{CalculateQuarterMethods.CalculateQuarter(orderPlaced.UtcDateTime)}");

var range = CalculateQuarterMethods.CalculateQuarterDates(new DateTime(2023, 12, 30));

Console.WriteLine($"Start: {range.StartQuarterDate:yyyy-MM-dd}");
Console.WriteLine($"End:   {range.EndQuarterDate:yyyy-MM-dd}");

var lastAfternoon = new DateTime(2023, 12, 31, 15, 30, 0);
var nextQuarterStart = range.StartQuarterDate.AddMonths(3);

Console.WriteLine(lastAfternoon <= range.EndQuarterDate);
Console.WriteLine(lastAfternoon >= range.StartQuarterDate && lastAfternoon < nextQuarterStart);

var fiscalYearStart = new DateTime(2025, 10, 1);

Console.WriteLine(CalculateQuarterMethods.CalculateFiscalQuarterOffset(new DateTime(2025, 10, 1), fiscalYearStart));
Console.WriteLine(CalculateQuarterMethods.CalculateFiscalQuarterOffset(new DateTime(2026, 1, 15), fiscalYearStart));
Console.WriteLine(CalculateQuarterMethods.CalculateFiscalQuarterOffset(new DateTime(2026, 9, 30), fiscalYearStart));