using CsvHelper;

namespace WritingCSV.Mapped;

// A class we cannot annotate, such as one from another library.
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsLiving { get; set; }
}

[CsvRecordMap(typeof(Person))]
public partial class PersonMap
{
    [CsvColumn("Identifier", Index = 0)]
    public int Id { get; set; }
    [CsvColumn(Index = 2)]
    public string Name { get; set; } = string.Empty;
    [CsvColumn(Index = 1)]
    public bool IsLiving { get; set; }
}
