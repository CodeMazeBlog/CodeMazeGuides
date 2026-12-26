namespace StringVsString;

public static class SameType
{
    public static string WithKeyword()
    {
        string foo = "hi";
        string bar = "there!";

        return $"{foo} {bar}";
    }

    public static string WithClassName()
    {
        String foo = "hi";
        String bar = "there!";

        return $"{foo} {bar}";
    }

    public static string WithBoth()
    {
        string foo = "hi";
        String bar = "there!";

        return $"{foo} {bar}";
    }
}
