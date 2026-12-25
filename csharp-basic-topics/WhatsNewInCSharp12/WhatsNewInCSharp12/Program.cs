using Builder = System.Text.StringBuilder;
using MyArray = int[];
using MyTuple = (int X, int Y);

// Primary constructors
var employee = new Employee("Jane", "Doe", "Main Street 1", 7);
employee.Reset();

Console.WriteLine($"Name: '{employee.Name}'");
Console.WriteLine($"Identifier: '{employee.EmployeeIdentifier}'");

// Collection expressions
int[] fibonacci = [0, 1, 1, 2, 3, 5, 8, 13];

var red = "red";
var green = "green";
var blue = "blue";

Span<string> rgbColors = [red, green, blue];

int Sum(IEnumerable<int> values) => values.Sum();

Console.WriteLine(Sum([0, 1, 1, 2, 3, 5, 8, 13]));

int[] numbersToThree = [1, 2, 3];
int[] fourAndFive = [4, 5];

int[] numbersToFiveIncludingZero = [0, .. numbersToThree, .. fourAndFive];

Console.WriteLine(string.Join(", ", numbersToFiveIncludingZero));

// Inline arrays
var inlineArray = new IntBuffer();

for (int i = 0; i < 10; i++)
{
    inlineArray[i] = i;
}

foreach (var item in inlineArray)
{
    Console.Write($"{item} ");
}

Console.WriteLine();

Span<int> elements = inlineArray;

Console.WriteLine(elements.Length);
Console.WriteLine(elements.ToArray().Sum());

// Default lambda parameters
var incrementBy = (int start, int increment = 1) => start + increment;

Console.WriteLine(incrementBy(5));
Console.WriteLine(incrementBy(5, 2));

// Ref readonly parameters
void RefReadOnlyModifier(ref readonly int number)
{
    Console.WriteLine($"Passed number: {number}");
    // number++; // error CS8331
}

var argument = 5;
RefReadOnlyModifier(ref argument);
RefReadOnlyModifier(in argument);

// The two calls below compile with a warning on purpose
#pragma warning disable CS9192, CS9193
RefReadOnlyModifier(argument); // warning CS9192
RefReadOnlyModifier(5);        // warning CS9193
#pragma warning restore CS9192, CS9193

// Aliases for any type
MyArray myArray = [1, 2, 3];
MyTuple myTuple = (1, 2);

Console.WriteLine($"{myArray.Length} elements, X is {myTuple.X} and Y is {myTuple.Y}");

var builder = new Builder("Built with an alias");
Console.WriteLine(builder);

// Experimental attribute
#pragma warning disable Exp_001
var myExperimentalClass = new MyExperimentalClass();
myExperimentalClass.DoExperiment();
