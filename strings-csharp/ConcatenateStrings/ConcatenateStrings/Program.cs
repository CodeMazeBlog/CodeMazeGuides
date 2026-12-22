using ConcatenateStrings;

string foo = "Morning!";
string bar = "Nice day for fishing, ain't it?";

Console.WriteLine(StringConcatenationExamples.Plus(foo, bar));
Console.WriteLine(StringConcatenationExamples.PlusWithLiterals());
Console.WriteLine(StringConcatenationExamples.PlusWithNumbers(2, 3));
Console.WriteLine(StringConcatenationExamples.PlusWithNumbersInParentheses(2, 3));
Console.WriteLine(StringConcatenationExamples.PlusEquals([foo, " ", bar]));
Console.WriteLine(StringConcatenationExamples.Format(foo, bar));
Console.WriteLine(StringConcatenationExamples.Concat(foo, bar));
Console.WriteLine(StringConcatenationExamples.ConcatCollection([foo, " ", bar]));
Console.WriteLine(StringConcatenationExamples.Interpolation(foo, bar));
Console.WriteLine(StringConcatenationExamples.Join([foo, bar]));
Console.WriteLine(StringConcatenationExamples.JoinNumbers([1, 2, 3, 4, 5, 6, 7, 8, 9]));
Console.WriteLine(StringConcatenationExamples.Append(foo, bar));

try
{
    Console.WriteLine(StringConcatenationExamples.FormatWithMissingArgument(foo, bar));
}
catch (FormatException exception)
{
    Console.WriteLine($"{exception.GetType().Name}: {exception.Message}");
}

string[] foobar = [foo, bar];

Print("+ operator", () => StringConcatenationExamples.Plus(foo, bar));
Print("String.Format()", () => StringConcatenationExamples.Format(foo, bar));
Print("String.Concat()", () => StringConcatenationExamples.Concat(foo, bar));
Print("Interpolation", () => StringConcatenationExamples.Interpolation(foo, bar));
Print("String.Join()", () => StringConcatenationExamples.Join(foobar));
Print("StringBuilder", () => StringConcatenationExamples.Append(foo, bar));

foreach (int count in new[] { 3, 10, 100, 1000 })
{
    long plusEquals = MemoryComparison.MeasureAllocatedBytes(() => MemoryComparison.AppendWithPlusEquals(count));
    long stringBuilder = MemoryComparison.MeasureAllocatedBytes(() => MemoryComparison.AppendWithStringBuilder(count));

    Console.WriteLine($"{count} strings: += {plusEquals} bytes, StringBuilder {stringBuilder} bytes");
}

static void Print(string name, Func<string> concatenate)
{
    Console.WriteLine($"{name}: {MemoryComparison.MeasureAllocatedBytes(concatenate)} bytes");
}
