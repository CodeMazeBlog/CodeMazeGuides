using System.Text;

var newStringBuilder = new StringBuilder();

Console.WriteLine($"Length: {newStringBuilder.Length}, capacity: {newStringBuilder.Capacity}");

var filledStringBuilder = new StringBuilder("example string value");

if (filledStringBuilder.Length == 0)
{
    Console.WriteLine("StringBuilder is empty!");
}
else
{
    Console.WriteLine($"StringBuilder is not empty and length is {filledStringBuilder.Length} characters");
}

StringBuilder? missingStringBuilder = null;

if (missingStringBuilder is null or { Length: 0 })
{
    Console.WriteLine("missingStringBuilder is null or empty!");
}

var emptyStringBuilder = new StringBuilder();

var converted2String = emptyStringBuilder.ToString();

if (string.IsNullOrEmpty(converted2String))
{
    Console.WriteLine("emptyStringBuilder is empty!");
}

if (emptyStringBuilder.ToString() == "")
{
    Console.WriteLine("emptyStringBuilder is empty!");
}

if (emptyStringBuilder.ToString() == string.Empty)
{
    Console.WriteLine("emptyStringBuilder is empty!");
}

var blankStringBuilder = new StringBuilder("   ");

Console.WriteLine($"Length is zero: {blankStringBuilder.Length == 0}");
Console.WriteLine($"Only white space: {string.IsNullOrWhiteSpace(blankStringBuilder.ToString())}");

var reusedStringBuilder = new StringBuilder(100);
reusedStringBuilder.Append("example string value");

reusedStringBuilder.Clear();

Console.WriteLine($"Length: {reusedStringBuilder.Length}, capacity: {reusedStringBuilder.Capacity}");
