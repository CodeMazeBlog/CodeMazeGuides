namespace ClassesAndConstructors;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student(); //parameterless constructor
        Console.WriteLine($"[{student.GetFullName()}]");

        Student student10 = new Student();
        Student student20 = new Student();
        Student student30 = new Student();

        Student student1 = new Student("John", "Doe"); //overloaded constructor
        Console.WriteLine(student1.GetFullName());
    }
}
