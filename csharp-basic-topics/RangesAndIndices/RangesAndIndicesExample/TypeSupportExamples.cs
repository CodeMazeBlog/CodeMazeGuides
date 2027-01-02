namespace RangesAndIndicesExample;

public class TypeSupportExamples
{
    public static List<string> GetThreeElementsFromMiddle(List<string> names)
    {
        return names[3..6];
    }

    public static string[] ChangeArrayRange(string[] names)
    {
        var middle = names[3..6];
        middle[0] = "Changed";

        return names;
    }

    public static string[] ChangeSpanRange(string[] names)
    {
        var middle = names.AsSpan()[3..6];
        middle[0] = "Changed";

        return names;
    }
}
