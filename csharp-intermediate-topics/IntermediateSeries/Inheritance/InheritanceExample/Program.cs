namespace InheritanceExample;

class Program
{
    static void Main(string[] args)
    {
        XMLWriter xmlWriter = new XMLWriter("xmlFileName");
        xmlWriter.FormatXMLFile();
        xmlWriter.Write();
        Console.WriteLine(xmlWriter.FileName);

        JSONWriter jsonWriter = new JSONWriter("jsonFileName");
        jsonWriter.FormatJSONFile();
        jsonWriter.Write();
        Console.WriteLine(jsonWriter.FileName);

        XMLWriter xml = new XMLWriter("file.xml");
        Writer writer = xml;
        writer.Write();

        XMLWriter? newWriter = writer as XMLWriter;

        if (newWriter != null)
        {
            newWriter.FormatXMLFile();
        }
    }
}
