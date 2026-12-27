namespace PropertyAccessibility;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("John", "Doe");

        string name = student.Name; //call to a get block of the Name property
        Console.WriteLine(name);

        student.ChangeName("David");
        Console.WriteLine(student.Name);
    }
}
