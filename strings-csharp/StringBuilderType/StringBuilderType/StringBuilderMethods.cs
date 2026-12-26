using System.Globalization;
using System.Text;

namespace StringBuilderType;

public class StringBuilderMethods
{
    public List<string> TrackCapacity()
    {
        var steps = new List<string>();
        var stringBuilder = new StringBuilder();
        var capacity = 0;

        for (var i = 0; i < 20_000; i++)
        {
            stringBuilder.Append('x');

            if (stringBuilder.Capacity != capacity)
            {
                capacity = stringBuilder.Capacity;
                steps.Add($"Length: {stringBuilder.Length}, Capacity: {capacity}");
            }
        }

        return steps;
    }

    public StringBuilder[] Instantiate()
    {
        var value = "How to instantiate a StringBuilder";
        var index = value.IndexOf('H') + 7;
        var capacity = 30;
        var maxCapacity = 100;

        return
        [
            // Instantiate an empty StringBuilder
            new StringBuilder(),

            // Instantiate a StringBuilder and define a capacity
            new StringBuilder(capacity),

            // Instantiate a StringBuilder and define a capacity and maximum capacity
            new StringBuilder(capacity, maxCapacity),

            // Instantiate a StringBuilder from a string
            new StringBuilder(value),

            // Instantiate a StringBuilder from a string and define a capacity
            new StringBuilder(value, capacity),

            // Instantiate a StringBuilder from a substring and define a capacity
            new StringBuilder(value, index, value.Length - index, capacity)
        ];
    }

    public string ConvertToString()
    {
        var stringBuilder = new StringBuilder("Adding Text to a StringBuilder.");
        var stringOutcome = stringBuilder.ToString();

        return stringOutcome;
    }

    public StringBuilder Append()
    {
        var stringBuilder = new StringBuilder("Welcome, ");
        stringBuilder.Append("I hope you learned something.");

        return stringBuilder;
    }

    public StringBuilder AppendInterpolatedString()
    {
        var name = "Ana";
        var lessons = 12;

        var stringBuilder = new StringBuilder("Welcome, ");
        stringBuilder.Append($"{name}! You have {lessons} lessons left.");

        return stringBuilder;
    }

    public StringBuilder AppendLine()
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine("Welcome,");
        stringBuilder.AppendLine();
        stringBuilder.Append("I hope you learned something.");

        return stringBuilder;
    }

    public StringBuilder AppendFormat()
    {
        var culture = CultureInfo.GetCultureInfo("en-US");

        var stringBuilder = new StringBuilder("Welcome, ");
        stringBuilder.AppendFormat(culture, "to register for the full class, you need to pay a sum of {0:C}", 157);

        return stringBuilder;
    }

    public StringBuilder Insert()
    {
        var stringBuilder = new StringBuilder("Hi");
        stringBuilder.Insert(2, ", welcome to our blog");

        return stringBuilder;
    }

    public StringBuilder Replace()
    {
        var stringBuilder = new StringBuilder("Welcome, I hope you learned something");
        stringBuilder.Replace("learned", "gained");

        return stringBuilder;
    }

    public StringBuilder Remove()
    {
        var stringBuilder = new StringBuilder("Welcome, I hope you learned something today");
        stringBuilder.Remove(0, 9);

        return stringBuilder;
    }

    public StringBuilder Clear()
    {
        var stringBuilder = new StringBuilder("Welcome, I hope you learned something");
        stringBuilder.Clear();

        return stringBuilder;
    }

    public (int FinalLength, int CharactersInStrings, int BuilderCapacity) CompareAppends()
    {
        var text = "1234";
        var charactersInStrings = 0;

        for (var i = 0; i < 1000; i++)
        {
            text += i;
            charactersInStrings += text.Length;
        }

        var stringBuilder = new StringBuilder("1234");

        for (var i = 0; i < 1000; i++)
        {
            stringBuilder.Append(i);
        }

        return (text.Length, charactersInStrings, stringBuilder.Capacity);
    }
}
