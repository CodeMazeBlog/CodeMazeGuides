namespace PropertiesExample;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("John", "Doe");

        string name = student.Name; //call to a get block of the Name property
        string lastName = student.LastName; //call to a get block of the LastName property
        Console.WriteLine($"{name} {lastName}");

        student.Name = "David"; //call to a set block of the Name property
        student.LastName = "Dauni"; //call to a set block of the LastName property
        Console.WriteLine(student.GetFullName());

        Point point = new Point();

        point.X = 15;
        Console.WriteLine(point.X);

        point.X = -15;
        Console.WriteLine(point.X);
    }
}
