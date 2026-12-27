namespace DictionaryExamples;

class Program
{
    public static void CreateDictionaries()
    {
        Dictionary<string, int> dictExample = new Dictionary<string, int>();
        Console.WriteLine(dictExample.Count);

        Dictionary<string, int> dictExample1 = new Dictionary<string, int>(5);
        Console.WriteLine(dictExample1.Count);

        dictExample1.Add("First", 100);
        Dictionary<string, int> dictExample2 = new Dictionary<string, int>(dictExample1);
        Console.WriteLine(dictExample2.Count);

        int number = dictExample2["First"];
        Console.WriteLine(number);
    }

    public static void UseDictionaryMethods()
    {
        Dictionary<string, int> dictExample = new Dictionary<string, int>();

        dictExample.Add("First", 100);
        dictExample.Add("Second", 200);
        dictExample.Add("Third", 300);

        foreach (var item in dictExample)
        {
            Console.WriteLine($"Key: {item.Key}, value: {item.Value}");
        }
        Console.WriteLine();

        dictExample.Remove("Second");

        foreach (var item in dictExample)
        {
            Console.WriteLine($"Key: {item.Key}, value: {item.Value}");
        }
        Console.WriteLine();

        if (dictExample.ContainsKey("First"))
        {
            Console.WriteLine("It contains key");
        }

        if (dictExample.ContainsValue(300))
        {
            Console.WriteLine("It contains value");
        }
        Console.WriteLine();

        if (dictExample.TryGetValue("Second", out int secondValue))
        {
            Console.WriteLine(secondValue);
        }
        else
        {
            Console.WriteLine("There is no key Second");
        }
        Console.WriteLine();

        Console.WriteLine(dictExample.Count);

        foreach (var key in dictExample.Keys)
        {
            Console.WriteLine(key);
        }

        foreach (var value in dictExample.Values)
        {
            Console.WriteLine(value);
        }
        Console.WriteLine();

        dictExample.Clear();
        Console.WriteLine(dictExample.Count);
    }

    static void Main(string[] args)
    {
        CreateDictionaries();
        UseDictionaryMethods();
    }
}
