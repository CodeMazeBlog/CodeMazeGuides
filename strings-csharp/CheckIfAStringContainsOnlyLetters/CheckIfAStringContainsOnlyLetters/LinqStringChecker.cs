using System.Text;

namespace CheckIfAStringContainsOnlyLetters;

public static class LinqStringChecker
{
    public static bool IsOnlyLetters(string text)
    {
        return text.All(char.IsLetter);
    }

    public static bool IsOnlyAsciiLetters(string text)
    {
        return text.All(char.IsAsciiLetter);
    }

    public static bool IsOnlyLettersByRune(string text)
    {
        return text.EnumerateRunes().All(Rune.IsLetter);
    }
}
