namespace HowToEfficientlyRandomizeAnArray;

public static class ArrayFunctions
{
    public static int[] GetOrderedArray(int numberOfElements)
    {
        var array = new int[numberOfElements];

        for (int i = 0; i < numberOfElements; i++)
        {
            array[i] = i;
        }

        return array;
    }

    public static int[] RandomizeWithRandomShuffle(int[] array)
    {
        Random.Shared.Shuffle(array);

        return array;
    }

    public static int[] RandomizeWithLinqShuffle(int[] array) =>
        array.Shuffle().ToArray();

    public static int[] RandomizeWithOrderByAndGuid(int[] array) =>
        array.OrderBy(x => Guid.NewGuid()).ToArray();

    public static int[] RandomizeWithOrderByAndRandom(int[] array) =>
        array.OrderBy(x => Random.Shared.Next()).ToArray();

    public static int[] RandomizeWithFisherYates(int[] array)
    {
        int count = array.Length;

        while (count > 1)
        {
            int i = Random.Shared.Next(count--);
            (array[i], array[count]) = (array[count], array[i]);
        }

        return array;
    }

    public static int[] RandomizeWithFisherYatesCopiedArray(int[] array)
    {
        int count = array.Length;
        var arrayCopy = new int[count];

        Array.Copy(array, arrayCopy, count);

        while (count > 1)
        {
            int i = Random.Shared.Next(count--);
            (arrayCopy[i], arrayCopy[count]) = (arrayCopy[count], arrayCopy[i]);
        }

        return arrayCopy;
    }

    // Don't do this: a random comparison doesn't shuffle fairly, and the sort can throw.
    public static int[] RandomizeWithRandomComparison(int[] array)
    {
        Array.Sort(array, (x, y) => Random.Shared.Next(-1, 2));

        return array;
    }

    public static Dictionary<string, int> CountOrders(Func<int[], int[]> randomize, int runs)
    {
        var counts = new Dictionary<string, int>();

        for (int i = 0; i < runs; i++)
        {
            var order = string.Concat(randomize([1, 2, 3]));
            counts[order] = counts.GetValueOrDefault(order) + 1;
        }

        return counts;
    }
}
