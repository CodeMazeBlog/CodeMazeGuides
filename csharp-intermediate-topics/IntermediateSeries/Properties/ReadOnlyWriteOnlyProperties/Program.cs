namespace ReadOnlyWriteOnlyProperties;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("John", "Doe");

        string name = student.Name; //we can only read the Name property
        Console.WriteLine(name);

        student.LastName = "Dauni"; //we can only set the LastName property
        Console.WriteLine(student.GetFullName());
    }
}
