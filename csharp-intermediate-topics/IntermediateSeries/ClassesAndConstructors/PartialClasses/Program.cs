namespace PartialClasses;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("John", "Doe");
        Console.WriteLine(student.GetFullName());
    }
}
