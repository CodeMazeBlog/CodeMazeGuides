namespace HidingAndOverriding;

class Program
{
    static void Main(string[] args)
    {
        XMLWriter xmlWriter = new XMLWriter();
        Writer writer = xmlWriter;

        xmlWriter.SetName();
        writer.SetName();

        xmlWriter.CalculateFileSize();
        writer.CalculateFileSize();

        JSONWriter jsonWriter = new JSONWriter();
        jsonWriter.CalculateFileSize();
    }
}
