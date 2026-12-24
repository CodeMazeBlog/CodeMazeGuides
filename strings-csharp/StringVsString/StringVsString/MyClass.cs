namespace StringVsString;

public class MyClass
{
    protected class String
    {
    }

    public string Example(DateTime date)
    {
        var foo = string.Format("Hello, today is {0}.", date.DayOfWeek);
        string bar = "Goodbye";

        return $"{foo} {bar}";
    }
}

public class MyClass<TElement>
{
    public IEnumerable<TElement> String { get; set; } = [];

    public string Example(DateTime date)
    {
        return string.Format("Hello, today is {0}.", date.DayOfWeek);
    }
}
