namespace BreakAndContinueStatementsInCsharp;

public static class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("We're looping from 1 to 10!");

        Console.WriteLine("Here's a loop that breaks just before printing 5");
        BreakLoopAt5();

        Console.WriteLine("Here's a loop that continues for non-multiples of 3");
        ContinueLoopForNonMultiplesOf3();

        Console.WriteLine("Here's a loop that uses both statements");
        SkipAndStopReadings([21, -999, 23, 40, 22]);

        string[][] seats =
        [
            ["taken", "taken", "taken"],
            ["taken", "free", "taken"],
            ["free", "free", "free"]
        ];

        Console.WriteLine("Here are nested loops that end with a labeled break");
        BreakOutOfNestedLoops(seats);

        Console.WriteLine("Here are nested loops that end with a return");
        PrintFirstFreeSeat(seats);

        Console.WriteLine("Here is a labeled continue");
        PrintFullRows(seats);

        Console.WriteLine("Here is a switch inside a loop");
        RunCommands(["start", "status", "stop", "start"]);
    }

    public static void BreakLoopAt5()
    {
        for (var i = 1; i <= 10; i++)
        {
            if (i == 5)
            {
                break;
            }

            Console.WriteLine($"Our current number is: {i}");
        }
    }

    public static void ContinueLoopForNonMultiplesOf3()
    {
        var number = 0;
        while (number < 10)
        {
            number++;
            if (number % 3 != 0)
            {
                continue;
            }

            Console.WriteLine($"{number} is a multiple of 3");
        }
    }

    public static void SkipAndStopReadings(int[] readings)
    {
        foreach (var reading in readings)
        {
            if (reading == -999)
            {
                continue;
            }

            if (reading > 35)
            {
                break;
            }

            Console.WriteLine($"Temperature: {reading}");
        }
    }

    public static void BreakOutOfNestedLoops(string[][] seats)
    {
        rows: for (var row = 0; row < seats.Length; row++)
        {
            for (var seat = 0; seat < seats[row].Length; seat++)
            {
                if (seats[row][seat] == "free")
                {
                    Console.WriteLine($"First free seat: row {row + 1}, seat {seat + 1}");
                    break rows;
                }
            }
        }
    }

    public static void PrintFirstFreeSeat(string[][] seats)
    {
        for (var row = 0; row < seats.Length; row++)
        {
            for (var seat = 0; seat < seats[row].Length; seat++)
            {
                if (seats[row][seat] == "free")
                {
                    Console.WriteLine($"First free seat: row {row + 1}, seat {seat + 1}");
                    return;
                }
            }
        }
    }

    public static void PrintFullRows(string[][] seats)
    {
        nextRow: for (var row = 0; row < seats.Length; row++)
        {
            foreach (var seat in seats[row])
            {
                if (seat == "free")
                {
                    continue nextRow;
                }
            }

            Console.WriteLine($"Row {row + 1} is full");
        }
    }

    public static void RunCommands(string[] commands)
    {
        commandLoop: foreach (var command in commands)
        {
            switch (command)
            {
                case "stop":
                    Console.WriteLine("Stopping");
                    break commandLoop;
                default:
                    Console.WriteLine($"Running {command}");
                    break;
            }
        }
    }
}
