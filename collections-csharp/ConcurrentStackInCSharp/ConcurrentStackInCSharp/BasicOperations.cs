using System.Collections.Concurrent;

namespace ConcurrentStackInCSharp;

public static class BasicOperations
{
    public static void Run()
    {
        List<int> numbers = [1, 2, 3, 4];
        var stackFromList = new ConcurrentStack<int>(numbers);

        var intStack = new ConcurrentStack<int>();

        for (int i = 0; i < 4; i++)
        {
            intStack.Push(i);
        }

        intStack.Clear();
        intStack.PushRange([1, 2, 3, 4]);

        intStack.Clear();
        intStack.PushRange([1, 2, 3, 4], 0, 4);

        foreach (var item in intStack)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        bool peekSucceeded = intStack.TryPeek(out int topItem);
        if (peekSucceeded)
        {
            Console.WriteLine("Peek Succeeded");
            Console.WriteLine($"Value of topItem: {topItem}");
        }
        else
        {
            Console.WriteLine("Peek Failed");
        }

        bool isPopSuccessful = intStack.TryPop(out int poppedItem);
        if (isPopSuccessful)
        {
            Console.WriteLine($"Popped Item : {poppedItem}");
        }
        else
        {
            Console.WriteLine("Failed to pop");
        }

        var numbersStack = new ConcurrentStack<int>([1, 2, 3, 4, 5]);
        var outputArr = new int[3];

        int poppedItemsCount = numbersStack.TryPopRange(outputArr);
        if (poppedItemsCount > 0)
        {
            Console.WriteLine($"Number of items popped: {poppedItemsCount}");
            Console.WriteLine($"Popped Items : {string.Join(" ", outputArr.Take(poppedItemsCount))}");
        }
        else
        {
            Console.WriteLine("Failed to pop");
        }

        // Don't do this: another thread can take the last item after the check
        if (!intStack.IsEmpty)
        {
            intStack.TryPop(out int uncheckedItem);
            Console.WriteLine($"Processing {uncheckedItem}");
        }

        var workItems = new ConcurrentStack<int>([1, 2, 3]);

        while (workItems.TryPop(out int workItem))
        {
            Console.WriteLine($"Processing {workItem}");
        }

        Console.WriteLine($"Is empty: {workItems.IsEmpty}");
    }
}
