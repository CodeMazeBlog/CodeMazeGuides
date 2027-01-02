namespace RemoveDuplicatesFromAnArray;

class Program
{
    private static readonly RemoveDuplicateElements _duplicatesRemoval = new RemoveDuplicateElements();
    
    static void Main(string[] args)
    {
        string[] arrayWithDuplicateValues = ["value1", "value1", "value2", "value2"];
        Console.WriteLine("Input = {0}", string.Join(",", arrayWithDuplicateValues));

        Console.WriteLine();
        Console.WriteLine("Remove duplicates with distinct linq method");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.WithDistinctLINQMethod(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with distinct linq method, ignoring upper and lower case");
        string[] mixedCaseArray = ["Lovely", "lovely", "Boy"];
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.WithDistinctIgnoringCase(mixedCaseArray)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with groupby and select linq method");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.WithGroupByAndSelectLINQMethod(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Find the values that repeat");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.FindRepeatedValues(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with hashset linq method");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.ByHashing(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates by creating an hashset from the array");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.ByConvertingToHashSet(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with for loop by shifting elements in the array");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.IterationAndShiftingElements([.. arrayWithDuplicateValues])));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with for loop by swapping elements in the array");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.IterationAndSwappingElements([.. arrayWithDuplicateValues])));
        Console.WriteLine();

        Console.WriteLine("Swapping doesn't keep the order and changes the array we pass in");
        string[] phrase = ["Lovely", "Boy", "Lovely", "Sunny", "Day"];
        var swappedArray = _duplicatesRemoval.IterationAndSwappingElements(phrase);
        Console.WriteLine(string.Join(", ", swappedArray)); // Lovely, Boy, Day, Sunny
        Console.WriteLine(string.Join(", ", phrase));       // Lovely, Boy, Day, Sunny, Day
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with for loop and dictionary");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.IterationWithDictionary(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with for loop and dictionary updated");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.IterationWithDictionaryOpt(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.WriteLine("Remove duplicates with recursion and extra list");
        Console.WriteLine("Output = {0}", string.Join(",", _duplicatesRemoval.RecursiveMethod(arrayWithDuplicateValues)));
        Console.WriteLine();

        Console.ReadLine();
    }
}