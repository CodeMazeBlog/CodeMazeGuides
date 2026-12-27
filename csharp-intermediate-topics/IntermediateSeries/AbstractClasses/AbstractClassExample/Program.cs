namespace AbstractClassExample;

class Program
{
    static void Main(string[] args)
    {
        XmlWriter xmlWriter = new XmlWriter();
        JsonWriter jsonWriter = new JsonWriter();

        xmlWriter.WriteFile(); //method from the abstract class
        jsonWriter.WriteFile();

        xmlWriter.FormatFile(); //overridden abstract method
        jsonWriter.FormatFile();
    }
}
