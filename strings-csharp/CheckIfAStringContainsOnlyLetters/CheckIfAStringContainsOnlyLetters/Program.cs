
using CheckIfAStringContainsOnlyLetters;

var text = "hello";

var ret = LinqStringChecker.IsOnlyLetters(text) ? "is" : "is not";
Console.WriteLine($"Linq checker: {text} {ret} composed only by letters");

ret = RegexStringChecker.IsOnlyLetters(text) ? "is" : "is not";
Console.WriteLine($"Regex checker: {text} {ret} composed only by letters");

ret = NativeStringChecker.IsOnlyAsciiLettersByPatternMatching(text) ? "is" : "is not";
Console.WriteLine($"Native Pattern Matching: {text} {ret} composed only by letters");

ret = NativeStringChecker.IsOnlyAsciiLettersBySwitchCase(text) ? "is" : "is not";
Console.WriteLine($"Native switch-case: {text} {ret} composed only by letters");

Console.WriteLine();

(string Label, string Value)[] edgeCases =
[
    ("Ola with a precomposed accent", "Ol\u00E1"),
    ("Ola with a combining accent", "Ola\u0301"),
    ("empty string", ""),
    ("abc with a trailing newline", "abc\n"),
    ("letter outside the BMP + bc", "\U0001D49Cbc"),
];

foreach (var (label, value) in edgeCases)
{
    Console.WriteLine($"{label}: IsLetter={LinqStringChecker.IsOnlyLetters(value)}, " +
        $"Rune={LinqStringChecker.IsOnlyLettersByRune(value)}, " +
        $"Regex={RegexStringChecker.IsOnlyLetters(value)}, " +
        $"IsAsciiLetter={LinqStringChecker.IsOnlyAsciiLetters(value)}");
}
