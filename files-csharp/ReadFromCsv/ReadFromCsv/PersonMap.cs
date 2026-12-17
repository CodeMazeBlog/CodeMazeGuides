using CsvHelper;

namespace ReadFromCsv.Mapped;

// A class we cannot annotate, such as one from another library.
public class Person
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsLiving { get; set; }
    public DateTime DateOfBirth { get; set; }
}

[CsvRecordMap(typeof(Person))]
public partial class PersonMap
{
    [CsvColumn(Index = 0)]
    public int Id { get; set; }
    [CsvColumn(Index = 1)]
    public string? Name { get; set; }
    [CsvColumn(Index = 2)]
    public bool IsLiving { get; set; }
    [CsvColumn(Index = 3)]
    public DateTime DateOfBirth { get; set; }
}
