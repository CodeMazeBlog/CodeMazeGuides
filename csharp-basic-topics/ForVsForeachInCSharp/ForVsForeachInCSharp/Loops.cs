namespace ForVsForeachInCSharp;

public static class Loops
{
    public static void PrintArrayWithFor(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.WriteLine(array[i]);
        }
    }

    public static void PrintArrayWithForeach(int[] array)
    {
        foreach (var element in array)
        {
            Console.WriteLine(element);
        }
    }

    public static long SumWithFor(List<int> data)
    {
        var sum = 0L;
        for (int i = 0; i < data.Count; i++)
        {
            sum += data[i];
        }

        return sum;
    }

    public static long SumWithForEach(List<int> data)
    {
        var sum = 0L;
        foreach (var val in data)
        {
            sum += val;
        }

        return sum;
    }
}
