namespace StringVsString;

public static class Identifiers
{
    public static bool UseBothAsVariableNames(DateTime value)
    {
        var String = value;
        var @string = value;

        return String == @string;
    }

    public static string GetClassName() => nameof(String);

    public static string GetMemberName() => nameof(string.Length);

    public static (Type Keyword, Type ClassName) GetTypes() => (typeof(string), typeof(String));
}
