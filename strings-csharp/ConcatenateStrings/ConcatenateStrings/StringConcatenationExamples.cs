using System.Text;

namespace ConcatenateStrings;

public static class StringConcatenationExamples
{
    public static string Plus(string foo, string bar)
    {
        return foo + " " + bar;
    }

    public static string PlusWithLiterals()
    {
        return "Morning!" + " " + "Nice day for fishing, ain't it?";
    }

    public static string PlusWithNumbers(int morning, int evening)
    {
        return "Fish caught: " + morning + evening;
    }

    public static string PlusWithNumbersInParentheses(int morning, int evening)
    {
        return "Fish caught: " + (morning + evening);
    }

    public static string PlusEquals(string[] foobar)
    {
        string plusEqualsResult = String.Empty;

        for (var index = 0; index < foobar.Length; index++)
        {
            plusEqualsResult += foobar[index];
        }

        return plusEqualsResult;
    }

    public static string Format(string foo, string bar)
    {
        return String.Format("{0} {1}", foo, bar);
    }

    public static string FormatWithMissingArgument(string foo, string bar)
    {
        return String.Format("{0} {1} {2}", foo, bar);
    }

    public static string Concat(string? foo, string? bar)
    {
        return String.Concat(foo, " ", bar);
    }

    public static string ConcatCollection(IEnumerable<string> values)
    {
        return String.Concat(values);
    }

    public static string Interpolation(string foo, string bar)
    {
        return $"{foo} {bar}";
    }

    public static string Join(string[] foobar)
    {
        return String.Join(" ", foobar);
    }

    public static string JoinNumbers(int[] array)
    {
        return String.Join(",", array);
    }

    public static string Append(string foo, string bar)
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.Append(foo);
        stringBuilder.Append(" ");
        stringBuilder.Append(bar);

        return stringBuilder.ToString();
    }
}
