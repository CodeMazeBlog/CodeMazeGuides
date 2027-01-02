namespace ExtensionMethods;

class Program
{
    public static string FirstLetterUpperCase(string word)
    {
        char letter = Char.ToUpper(word[0]);
        string remaining = word.Substring(1);

        return letter + remaining;
    }

    static void Main(string[] args)
    {
        string word = "football";
        string newWord = FirstLetterUpperCase(word);
        Console.WriteLine(newWord);

        string extendedWord = word.FirstLetterUpperCase();
        Console.WriteLine(extendedWord);
    }
}
