using GenerateChessBoard;

Print2DArrayChessBoard.Display();

int[,] sales =
{
    { 120, 85, 9 },
    { 1040, 7, 310 },
    { 66, 512, 48 }
};

ArrayPrinter.Print2DArray(sales);

int[][] weeklyOrders =
[
    [5, 3, 8, 12],
    [2, 9],
    [7, 1, 4]
];

ArrayPrinter.PrintJaggedArray(weeklyOrders);
