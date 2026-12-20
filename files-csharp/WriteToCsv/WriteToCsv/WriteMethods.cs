using CsvHelper;

namespace WritingCSV;

public static class WriteMethods
{
    public static void WritePersonsWithDoB()
    {
        using var csv = CsvWriter.ToFile("filePersonsWithDoB.csv");

        csv.WriteRecords(CreatePersons());
    }

    public static List<Person> CreatePersons() =>
    [
        new Person { Id = 1, IsLiving = true, Name = "John", DateOfBirth = new DateTime(2006, 3, 5) },
        new Person { Id = 2, IsLiving = true, Name = "Steve", DateOfBirth = new DateTime(1998, 3, 9) },
        new Person { Id = 3, IsLiving = true, Name = "James", DateOfBirth = new DateTime(1994, 3, 8) }
    ];

    public static void WriteWithDefaultSettings(string path = "filePersons.csv")
    {
        using var csv = CsvWriter.ToFile(path);

        csv.WriteRecords(CreatePersons());
    }

    public static void WriteWithoutHeader(string path = "filePersons.csv")
    {
        var options = new CsvWriterOptions
        {
            HasHeader = false
        };

        using var csv = CsvWriter.ToFile(path, options);

        csv.WriteRecords(CreatePersons());
    }

    public static void WriteWithRecordMap(string path = "filePersonsMapped.csv")
    {
        List<Mapped.Person> persons =
        [
            new() { Id = 1, IsLiving = true, Name = "John" },
            new() { Id = 2, IsLiving = true, Name = "Steve" },
            new() { Id = 3, IsLiving = true, Name = "James" }
        ];

        using var csv = CsvWriter.ToFile(path);

        csv.WriteRecords(persons);
    }

    public static void AppendPersons(string path = "filePersons.csv")
    {
        var options = new CsvWriterOptions
        {
            HasHeader = false
        };

        using var stream = File.Open(path, FileMode.Append);
        using var csv = CsvWriter.Create(stream, options);

        csv.WriteRecords(CreatePersons());
    }

    public static string WriteTrickyValues(CsvWriterOptions? options = null)
    {
        List<Contact> trickyContacts =
        [
            new Contact { Id = 1, Name = "Doe, John" },
            new Contact { Id = 2, Name = "He said \"hi\"" },
            new Contact { Id = 3, Name = "line1\nline2" },
            new Contact { Id = 4, Name = "=1+1" }
        ];

        using var writer = new StringWriter();
        using (var csv = CsvWriter.Create(writer, options, leaveOpen: true))
        {
            csv.WriteRecords(trickyContacts);
        }

        return writer.ToString();
    }

    public static async Task WritePersonsAsync(string path = "filePersons.csv")
    {
        await using var csv = CsvWriter.ToFile(path);

        await csv.WriteRecordsAsync(CreatePersons());
    }

    public static string WriteEmployees(CsvWriterOptions? options = null)
    {
        List<Employee> employees =
        [
            new Employee
            {
                Id = 1,
                Name = "Doe, John",
                Hired = new DateTime(2020, 3, 5),
                Salary = 1234.50m,
                Active = true,
                Region = "US",
                Nickname = null,
                Notes = "not written"
            }
        ];

        using var writer = new StringWriter();
        using (var csv = CsvWriter.Create(writer, options, leaveOpen: true))
        {
            csv.WriteRecords(employees);
        }

        return writer.ToString();
    }
}
