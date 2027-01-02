namespace DataTypesAndVariables;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(sizeof(uint));
        Console.WriteLine(uint.MinValue);
        Console.WriteLine(uint.MaxValue);

        int @int = 10;
        string @return = "This is a text";
        Console.WriteLine(@int);
        Console.WriteLine(@return);

        int age;
        double temperature, change;
        Student student;

        age = 30;
        temperature = 20.5;
        change = 4.5;
        Console.WriteLine(age);
        Console.WriteLine(temperature + change);

        int x = 5;
        int y = 145 + x;
        char p = 'p';
        p = 'A';
        Console.WriteLine(y);
        Console.WriteLine(p);

        student = new Student("John", 25);
        Console.WriteLine(student.Name);
    }
}

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
