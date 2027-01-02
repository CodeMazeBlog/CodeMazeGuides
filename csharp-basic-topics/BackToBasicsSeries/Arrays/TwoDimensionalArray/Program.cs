namespace TwoDimensionalArray;

class Program
{
    static void Main(string[] args)
    {
        int[,] numbersMultiDim = new int[3, 2] { { 1, 5 }, { 3, 8 }, { 6, 1 } };

        int number = numbersMultiDim[2, 1]; //third row on index 2 and second column on index 1
        Console.WriteLine($"The number on the position [2, 1] is {number}");

        for (int i = 0; i < numbersMultiDim.GetLength(0); i++)
        {
            for (int j = 0; j < numbersMultiDim.GetLength(1); j++)
            {
                Console.WriteLine(numbersMultiDim[i, j]);
            }
        }
    }
}
