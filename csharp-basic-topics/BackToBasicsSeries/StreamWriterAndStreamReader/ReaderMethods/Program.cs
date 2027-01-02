namespace ReaderMethods;

class Program
{
    public static void CreateTestFile()
    {
        StreamWriter sw = new StreamWriter("test.txt");

        sw.Write("First ");
        sw.WriteLine("line");
        sw.WriteLine("Second line");

        sw.Close();
    }

    public static void ReadCharacterByCharacter()
    {
        StreamReader sr = new StreamReader("test.txt");
        int x;
        char ch;

        x = sr.Read();
        Console.WriteLine($"The first character as a number: {x}");

        while (x != -1)
        {
            ch = (char)x;
            Console.Write(ch);
            x = sr.Read();
        }

        sr.Close();
    }

    public static void ReadLineByLine()
    {
        StreamReader sr = new StreamReader("test.txt");

        string? line = sr.ReadLine();
        while (line != null)
        {
            Console.WriteLine(line);
            line = sr.ReadLine();
        }

        sr.Close();
    }

    public static void ReadWholeFile()
    {
        StreamReader sr = new StreamReader("test.txt");

        string text = sr.ReadToEnd();
        Console.Write(text);

        string rest = sr.ReadToEnd();
        Console.WriteLine($"Characters left to read: {rest.Length}");

        sr.Close();
    }

    public static void ReadWithPeek()
    {
        StreamReader sr = new StreamReader("test.txt");
        string? line;

        while (sr.Peek() != -1)
        {
            line = sr.ReadLine();
            Console.WriteLine(line);
        }

        sr.Close();
    }

    static void Main(string[] args)
    {
        CreateTestFile();

        ReadCharacterByCharacter();
        ReadLineByLine();
        ReadWholeFile();
        ReadWithPeek();
    }
}
