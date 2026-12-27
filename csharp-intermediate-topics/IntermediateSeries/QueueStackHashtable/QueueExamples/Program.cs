using System.Collections;

namespace QueueExamples;

class Program
{
    public static void CreateQueues()
    {
        Queue<int> intCollection = new Queue<int>();
        Queue queueCollection = new Queue();

        Console.WriteLine(intCollection.Count);
        Console.WriteLine(queueCollection.Count);
    }

    public static void EnqueueElements()
    {
        Queue queueCollection = new Queue();
        queueCollection.Enqueue(54);
        queueCollection.Enqueue("John");
        queueCollection.Enqueue(54.10);

        foreach (var item in queueCollection)
        {
            Console.WriteLine(item);
        }
    }

    public static void DequeueElement()
    {
        Queue<int> queueCollection1 = new Queue<int>();
        queueCollection1.Enqueue(54);
        queueCollection1.Enqueue(17);
        queueCollection1.Enqueue(92);

        int number = queueCollection1.Dequeue();
        Console.WriteLine($"Removed element is: {number}");
        Console.WriteLine();

        foreach (var item in queueCollection1)
        {
            Console.WriteLine(item);
        }
    }

    public static void PeekAndClear()
    {
        Queue<int> queueCollection2 = new Queue<int>();
        queueCollection2.Enqueue(54);
        queueCollection2.Enqueue(17);
        queueCollection2.Enqueue(92);

        int peekNumber = queueCollection2.Peek();
        Console.WriteLine($"Returned element is: {peekNumber}");
        Console.WriteLine();

        foreach (var item in queueCollection2)
        {
            Console.WriteLine(item);
        }

        queueCollection2.Clear();
        Console.WriteLine(queueCollection2.Count);
    }

    static void Main(string[] args)
    {
        CreateQueues();
        EnqueueElements();
        DequeueElement();
        PeekAndClear();
    }
}
