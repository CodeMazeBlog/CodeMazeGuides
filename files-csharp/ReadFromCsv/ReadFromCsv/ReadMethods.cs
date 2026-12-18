using CsvHelper;

namespace ReadFromCsv;

public static class ReadMethods
{
    public static List<Person> ReadPersons()
    {
        var options = new CsvReaderOptions
        {
            Separator = ',',
            CommentPrefix = '#',
            HasHeader = false
        };

        using var csv = CsvReader.FromFile("filePersons.csv", options);

        return csv.GetRecords<Person>().ToList();
    }
}
