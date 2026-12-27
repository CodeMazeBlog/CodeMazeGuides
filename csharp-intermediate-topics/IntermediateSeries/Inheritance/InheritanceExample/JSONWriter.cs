namespace InheritanceExample;

public class JSONWriter : Writer
{
    public JSONWriter(string fileName)
        : base(fileName)
    {
    }

    public void FormatJSONFile()
    {
        Console.WriteLine("Formatting JSON file");
    }
}
