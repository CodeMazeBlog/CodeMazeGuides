class Program
{
    static void Main()
    {
#if NET11_0
        Console.WriteLine(".NET 11 - Hello from the STS release of .NET!");
#elif NET10_0
        Console.WriteLine(".NET 10 - Hello from the LTS release of .NET!");
#else
        Console.WriteLine("Hello from an unsupported framework or runtime!");
#endif

        Console.WriteLine("Hello, World!");
    }
}