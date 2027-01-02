namespace InterfaceExamples;

class Program
{
    static void Main(string[] args)
    {
        XmlWriter xmlWriter = new XmlWriter();
        JsonWriter jsonWriter = new JsonWriter();

        xmlWriter.WriteFile(); //method from an interface
        jsonWriter.WriteFile();

        xmlWriter.SetName(); //overridden method from a base class
        jsonWriter.SetName();

        IWriter writer = new XmlWriter();
        writer.WriteFile(); //method from an interface

        XmlFileWriter xmlFileWriter = new XmlFileWriter(xmlWriter);
        xmlFileWriter.Write();

        FileWriter fileWriter = new FileWriter(xmlWriter);
        fileWriter.Write();

        fileWriter = new FileWriter(jsonWriter);
        fileWriter.Write();

        xmlWriter.FormatFile();
    }
}
