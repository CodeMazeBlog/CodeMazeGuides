namespace GenericConstraints;

class Program
{
    static void Main(string[] args)
    {
        CollectionInitializer<Student> initializer = new CollectionInitializer<Student>(2);
        initializer.AddElementsToCollection(new Student("John", 25), new Student("Jane", 24));
        initializer.PrintNames();

        Student student = initializer.RetrieveElementOnIndex(1);

        Console.WriteLine($"Element on the selected index is: {student.Name}");
    }
}
