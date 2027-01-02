using StringBuilderType;

var methods = new StringBuilderMethods();

Console.WriteLine("---------- Length and capacity");
foreach (var step in methods.TrackCapacity())
{
    Console.WriteLine(step);
}

Console.WriteLine("---------- Constructors");
foreach (var stringBuilder in methods.Instantiate())
{
    Console.WriteLine($"Length: {stringBuilder.Length}, Capacity: {stringBuilder.Capacity}, MaxCapacity: {stringBuilder.MaxCapacity}");
}

Console.WriteLine("---------- Methods");
Console.WriteLine($"ToString: {methods.ConvertToString()}");
Console.WriteLine($"Append: {methods.Append()}");
Console.WriteLine($"Append with an interpolated string: {methods.AppendInterpolatedString()}");
Console.WriteLine($"AppendLine: {methods.AppendLine()}");
Console.WriteLine($"AppendFormat: {methods.AppendFormat()}");
Console.WriteLine($"Insert: {methods.Insert()}");
Console.WriteLine($"Replace: {methods.Replace()}");
Console.WriteLine($"Remove: {methods.Remove()}");
Console.WriteLine($"Length after Clear: {methods.Clear().Length}");

Console.WriteLine("---------- String and StringBuilder");
var (finalLength, charactersInStrings, builderCapacity) = methods.CompareAppends();
Console.WriteLine($"Final text: {finalLength} characters");
Console.WriteLine($"All strings created with +=: {charactersInStrings} characters");
Console.WriteLine($"StringBuilder capacity: {builderCapacity} characters");
