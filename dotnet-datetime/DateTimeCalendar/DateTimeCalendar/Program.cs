using System.Globalization;

var date = new DateTime(2023, 6, 18);

Calendar[] calendars =
[
    new GregorianCalendar(),
    new HijriCalendar(),
    new UmAlQuraCalendar(),
    new HebrewCalendar(),
    new ThaiBuddhistCalendar(),
    new ChineseLunisolarCalendar()
];

foreach (var calendar in calendars)
{
    var year = calendar.GetYear(date);
    var month = calendar.GetMonth(date);
    var day = calendar.GetDayOfMonth(date);

    Console.WriteLine($"{calendar.GetType().Name}: year {year}, month {month}, day {day}");
}

string[] cultureNames = ["en-US", "th-TH", "fa-IR"];

foreach (var name in cultureNames)
{
    var culture = new CultureInfo(name);
    Console.WriteLine($"{name}: {date.ToString("yyyy-MM-dd", culture)}");
}

Console.WriteLine($"Invariant: {date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
