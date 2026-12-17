using CsvHelper;

namespace WritingCSV;

[CsvRecord]
public partial class Contact
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
