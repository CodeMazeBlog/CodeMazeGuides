namespace GenericClass;

class Program
{
    static void Main(string[] args)
    {
        CollectionInitializer<int> initializer = new CollectionInitializer<int>(5);
        initializer.AddElementsToCollection(5, 8, 12, 74, 13);
        int[] collection = initializer.RetrieveAllElements();
        int number = initializer.RetrieveElementOnIndex(3);

        foreach (int element in collection)
        {
            Console.WriteLine(element);
        }

        Console.WriteLine();
        Console.WriteLine($"Element on the selected index is: {number}");

        CollectionInitializer<string> nameInitializer = new CollectionInitializer<string>(2);
        nameInitializer.AddElementsToCollection("John", "Jane");
        string name = nameInitializer.RetrieveElementOnIndex(1);

        Console.WriteLine($"Name on the selected index is: {name}");
    }
}
