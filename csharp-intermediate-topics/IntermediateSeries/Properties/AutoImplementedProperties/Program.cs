namespace AutoImplementedProperties;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("John", "Doe");
        Console.WriteLine(student.GetFullName());

        student.Name = "David";
        student.LastName = "Dauni";
        Console.WriteLine(student.GetFullName());
    }
}
