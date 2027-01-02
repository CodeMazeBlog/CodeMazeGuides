using System.Collections;

namespace HashtableExamples;

class Program
{
    public static void AddElements()
    {
        Hashtable hashTable = new Hashtable();
        hashTable.Add(Element.First, 174);
        hashTable.Add(Element.Second, "Sixty");
        hashTable.Add(Element.Third, 124.24);

        foreach (var key in hashTable.Keys)
        {
            Console.WriteLine($"Key: {key}, value: {hashTable[key]}");
        }
    }

    public static void RemoveElement()
    {
        Hashtable hashTable1 = new Hashtable();
        hashTable1.Add(Element.First, 174);
        hashTable1.Add(Element.Second, "Sixty");
        hashTable1.Add(Element.Third, 124.24);

        hashTable1.Remove(Element.Second);

        foreach (var key in hashTable1.Keys)
        {
            Console.WriteLine($"Key: {key}, value: {hashTable1[key]}");
        }
    }

    public static void FindAndClear()
    {
        Hashtable hashTable2 = new Hashtable();
        hashTable2.Add(Element.First, 174);
        hashTable2.Add(Element.Second, "Sixty");
        hashTable2.Add(Element.Third, 124.24);

        if (hashTable2.ContainsKey(Element.Second))
        {
            Console.WriteLine($"Collection contains key: {Element.Second} and its value is {hashTable2[Element.Second]}");
        }

        if (hashTable2.ContainsValue(174))
        {
            Console.WriteLine("Collection contains value: 174");
        }

        Console.WriteLine(hashTable2.Count);

        hashTable2.Clear();
        Console.WriteLine(hashTable2.Count);
    }

    public static void PrintKeysAndValues()
    {
        Hashtable hashTable3 = new Hashtable();
        hashTable3.Add(Element.First, 174);
        hashTable3.Add(Element.Second, "Sixty");
        hashTable3.Add(Element.Third, 124.24);

        var keys = hashTable3.Keys;
        foreach (var key in keys)
        {
            Console.WriteLine(key);
        }
        Console.WriteLine();

        var values = hashTable3.Values;
        foreach (var value in values)
        {
            Console.WriteLine(value);
        }
    }

    static void Main(string[] args)
    {
        AddElements();
        RemoveElement();
        FindAndClear();
        PrintKeysAndValues();
    }
}
