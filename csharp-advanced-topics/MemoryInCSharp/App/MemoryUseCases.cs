using System.Buffers;

namespace App;

public static class MemoryUseCases
{
    public static void CreateMemoryFromArray()
    {
        var numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var memory = new Memory<int>(numbers);

        Console.WriteLine(memory.Length);
    }

    public static void StackDataNeedsAnArray()
    {
        Span<int> stackSpan = stackalloc int[3];
        stackSpan[0] = 1;
        stackSpan[1] = 2;
        stackSpan[2] = 3;

        var stackMemory = stackSpan.ToArray().AsMemory();
        var heapArray = new[] { 4, 5, 6 };
        var heapMemory = heapArray.AsMemory();

        Console.WriteLine("Copied from the stack:");
        foreach (var item in stackMemory.Span)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nHeap array:");
        foreach (var item in heapMemory.Span)
        {
            Console.WriteLine(item);
        }
    }

    public static async Task ProcessMemoryAsync(Memory<int> memory)
    {
        await Task.Delay(1000);
        for (var index = 0; index < memory.Span.Length; index++)
        {
            var item = memory.Span[index];

            Console.WriteLine(item);
        }
    }

    public static void StringAsMemoryExtensionMethod()
    {
        const string str = "Hello Code Maze";
        var memory = str.AsMemory();
        var slice = memory.Slice(6, 9);

        Console.WriteLine(slice.ToString()); // "Code Maze"
    }

    public static void UseMemoryOwner()
    {
        using IMemoryOwner<int> owner = MemoryPool<int>.Shared.Rent(10);
        Console.WriteLine($"Rented {owner.Memory.Length} elements");
        var memory = owner.Memory.Slice(0, 10);

        for (var i = 0; i < memory.Length; i++)
        {
            memory.Span[i] = i;
        }
        foreach (var item in memory.Span)
        {
            Console.WriteLine(item);
        }
    }

    public static async Task ProcessFileAsync(string filePath)
    {
        using var owner = MemoryPool<byte>.Shared.Rent(4096);
        Memory<byte> buffer = owner.Memory.Slice(0, 4096);
        await using FileStream stream = File.OpenRead(filePath);

        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
        {
            var data = buffer.Slice(0, bytesRead);
            for (var index = 0; index < data.Span.Length; index++)
            {
                var b = data.Span[index];
                Console.Write((char)b);
            }

            Console.WriteLine();
        }
    }
}
