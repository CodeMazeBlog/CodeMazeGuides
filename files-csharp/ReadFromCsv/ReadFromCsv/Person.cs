using CsvHelper;

namespace ReadFromCsv;

[CsvRecord]
public partial class Person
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
