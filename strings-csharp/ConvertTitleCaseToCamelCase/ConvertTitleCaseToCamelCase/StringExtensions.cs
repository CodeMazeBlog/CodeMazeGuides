using System.Text.Json;
using System.Text.RegularExpressions;

namespace ConvertTitleCaseToCamelCase;

public static class StringExtensions
{
    public static string ToCamelCase(this string str)
    {
        var words = str.Split(['_', ' '], StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
            return string.Empty;

        var leadWord = Regex.Replace(words[0], @"^\p{Lu}+(?!\p{Ll})|^\p{Lu}",
            m => m.Value.ToLowerInvariant());

        var tailWords = words.Skip(1)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]);

        return $"{leadWord}{string.Join(string.Empty, tailWords)}";
    }

    public static string ToCamelCaseWithPolicies(this string str)
    {
        var pascalCase = JsonNamingPolicy.PascalCase.ConvertName(str.Replace('_', ' '));

        return JsonNamingPolicy.CamelCase.ConvertName(pascalCase);
    }
}
