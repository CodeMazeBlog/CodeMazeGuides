namespace RetryLogic;

public static class Simulation
{
    public static void FirstSimulationMethod()
    {
        const int forbiddenNumber = 3;

        Console.Write("Write a number: ");
        var number = int.Parse(Console.ReadLine() ?? "0");

        if (number == forbiddenNumber)
            throw new TimeoutException($"Simulated timeout for the number {forbiddenNumber}");

        Console.WriteLine("Not Equal");
    }

    public static int SecondSimulationMethod()
    {
        const int forbiddenNumber = 3;

        Console.Write("Write a number: ");
        var number = int.Parse(Console.ReadLine() ?? "0");

        if (number == forbiddenNumber)
            throw new TimeoutException($"Simulated timeout for the number {forbiddenNumber}");

        Console.WriteLine("Not Equal");

        return number;
    }
}
