namespace InheritanceExample;

public class XMLWriter : Writer
{
    public XMLWriter(string fileName)
        : base(fileName)
    {
    }

    public void FormatXMLFile()
    {
        Console.WriteLine("Formatting XML file");
    }
}
