using SumUpArrayElements;

int[] sourceArray = [3, 9, 4, 23, 7, 15, 14, 2, 59, 4];
var sumArrayElements = new SumArrayElements();

Console.WriteLine(sumArrayElements.ForLoop(sourceArray)); // 140
Console.WriteLine(sumArrayElements.ForeachLoop(sourceArray));
Console.WriteLine(sumArrayElements.ArrayForEach(sourceArray));
Console.WriteLine(sumArrayElements.EnumerableSum(sourceArray));
Console.WriteLine(sumArrayElements.ArraySum(sourceArray));
Console.WriteLine(sumArrayElements.Aggregate(sourceArray));
Console.WriteLine(sourceArray.Aggregate(0, (total, value) => total + value));

int[] largeValues = [int.MaxValue, 1];

Console.WriteLine(sumArrayElements.ForLoop(largeValues));   // -2147483648
Console.WriteLine(sumArrayElements.SumAsLong(largeValues)); // 2147483648

try
{
    Console.WriteLine(sumArrayElements.ArraySum(largeValues));  // throws OverflowException
}
catch (OverflowException exception)
{
    Console.WriteLine(exception.Message);
}