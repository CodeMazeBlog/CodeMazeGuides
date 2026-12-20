using CsvHelper;

namespace WritingCSV;

// The class-level [CsvOptions] takes effect only through options built from
// the class, CsvWriterOptions.For<Employee>(); a writer created with the
// default options ignores it.
[CsvRecord]
[CsvOptions(Separator = ';', HasHeader = false)]
public partial class Employee
{
    [CsvColumn("Identifier", Index = 0)]
    public int Id { get; set; }

    [CsvColumn("Full Name", Index = 1)]
    public string Name { get; set; } = string.Empty;

    [CsvColumn(Index = 2)]
    [CsvFormat("yyyy-MM-dd")]
    public DateTime Hired { get; set; }

    [CsvColumn(Index = 3)]
    [CsvCulture("de-DE")]
    public decimal Salary { get; set; }

    [CsvColumn(Index = 4)]
    [CsvBooleanValues("yes", "no")]
    public bool Active { get; set; }

    [CsvColumn(Index = 5)]
    [CsvConstant("EU")]
    public string Region { get; set; } = string.Empty;

    [CsvColumn(Index = 6)]
    [CsvNullValues("N/A")]
    public string? Nickname { get; set; }

    [CsvIgnore]
    public string Notes { get; set; } = string.Empty;
}
