using System.Collections;

namespace StackExamples;

class Program
{
    public static void CreateStacks()
    {
        Stack stack = new Stack();
        Stack<int> stackInt = new Stack<int>();

        Console.WriteLine(stack.Count);
        Console.WriteLine(stackInt.Count);
    }

    public static void PushElements()
    {
        Stack stackCollection1 = new Stack();
        stackCollection1.Push(328);
        stackCollection1.Push("Fifty Five");
        stackCollection1.Push(124.87);

        foreach (var item in stackCollection1)
        {
            Console.WriteLine(item);
        }
    }

    public static void PopElement()
    {
        Stack<int> stackCollection2 = new Stack<int>();
        stackCollection2.Push(328);
        stackCollection2.Push(55);
        stackCollection2.Push(124);

        int number = stackCollection2.Pop();
        Console.WriteLine($"Element removed from a collection is: {number}");
        Console.WriteLine();

        foreach (var item in stackCollection2)
        {
            Console.WriteLine(item);
        }
    }

    public static void PeekAndClear()
    {
        Stack<int> stackCollection3 = new Stack<int>();
        stackCollection3.Push(328);
        stackCollection3.Push(55);
        stackCollection3.Push(124);

        int peekNumber = stackCollection3.Peek();
        Console.WriteLine($"Element returned from a collection is: {peekNumber}");
        Console.WriteLine();

        foreach (var item in stackCollection3)
        {
            Console.WriteLine(item);
        }

        stackCollection3.Clear();
        Console.WriteLine(stackCollection3.Count);
    }

    static void Main(string[] args)
    {
        CreateStacks();
        PushElements();
        PopElement();
        PeekAndClear();
    }
}
