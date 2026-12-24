namespace GenerateChessBoard;

public static class ArrayPrinter
{
    public static void Print2DArray<T>(T[,] array)
    {
        var width = 0;

        foreach (var item in array)
        {
            width = Math.Max(width, $"{item}".Length);
        }

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Console.Write($"{array[i, j]}".PadLeft(width + 1));
            }

            Console.WriteLine();
        }
    }

    public static void PrintJaggedArray<T>(T[][] array)
    {
        foreach (var row in array)
        {
            Console.WriteLine(string.Join(" ", row));
        }
    }
}
