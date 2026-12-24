namespace ConcurrentStackInCSharp;

public class Program
{
    public static async Task Main()
    {
        Console.WriteLine("Simulating usage of Drawing tool...");
        await UseDrawingTool();
    }

    public static async Task UseDrawingTool()
    {
        DrawingTool tool = new();

        var task1 = Task.Run(() =>
        {
            Console.WriteLine(tool.PerformAction("Draw Circle"));
            Console.WriteLine(tool.UndoLastAction());
        });

        var task2 = Task.Run(() =>
        {
            Console.WriteLine(tool.PerformMultipleActions(
                "Draw Square",
                "Draw Triangle",
                "Draw Parallel Lines",
                "Draw Hexagon"));

            foreach (var action in tool.UndoLastNActions(4))
            {
                Console.WriteLine(action);
            }
        });

        var task3 = Task.Run(() =>
        {
            Console.WriteLine(tool.PerformAction("Color Circle Red"));
            Console.WriteLine(tool.UndoLastAction());
        });

        await Task.WhenAll(task1, task2, task3);
    }
}
