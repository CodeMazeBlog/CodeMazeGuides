using CsvHelper;

namespace WritingCSV;

[CsvRecord]
public partial class Person
{
    [CsvColumn("Identifier", Index = 0)]
    public int Id { get; set; }
    [CsvColumn(Index = 2)]
    public string Name { get; set; } = string.Empty;
    [CsvColumn(Index = 1)]
    public bool IsLiving { get; set; }
    [CsvFormat("yyyy-MM-dd")]
    public DateTime DateOfBirth { get; set; }
}
