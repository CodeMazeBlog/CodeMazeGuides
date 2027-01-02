namespace StringMethods;

class Program
{
    static void Main(string[] args)
    {
        string testString = "this is some string to use it for our example.";

        string partWithoutLength = testString.Substring(10);
        string partWithLength = testString.Substring(5, 10);

        Console.WriteLine(partWithoutLength);
        Console.WriteLine(partWithLength);

        int charPosition = testString.IndexOf('i');
        int stringPosition = testString.IndexOf("some");
        int charPosWithStartIndex = testString.IndexOf('s', 10);
        int stringPosWithStartIndex = testString.IndexOf("some", 10);

        Console.WriteLine(charPosition);
        Console.WriteLine(stringPosition);
        Console.WriteLine(charPosWithStartIndex);
        Console.WriteLine(stringPosWithStartIndex);

        int lastPosition = testString.LastIndexOf('o');
        int stringLastPosition = testString.LastIndexOf("is");

        Console.WriteLine(lastPosition);
        Console.WriteLine(stringLastPosition);

        bool containsResult = testString.Contains("for");

        Console.WriteLine(containsResult);

        bool startsWithResult = testString.StartsWith("bad");
        bool endsWithResult = testString.EndsWith("example");

        Console.WriteLine(startsWithResult);
        Console.WriteLine(endsWithResult);

        string shortenedString = testString.Remove(10);
        string shortenedStringWithCount = testString.Remove(10, 9);

        Console.WriteLine(shortenedString);
        Console.WriteLine(shortenedStringWithCount);

        string stringWithInsert = testString.Insert(13, "UPDATED ");

        Console.WriteLine(stringWithInsert);

        string lowerCaseString = testString.ToLower();

        Console.WriteLine(lowerCaseString);

        string upperCaseString = testString.ToUpper();

        Console.WriteLine(upperCaseString);

        Console.WriteLine(testString);
    }
}
