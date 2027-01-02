namespace EqualityOperators;

class Program
{
    static void Main(string[] args)
    {
        int a = 15;
        int b = 15;

        string s1 = "This is a string";
        string s2 = "This is a string";

        var student1 = new Student("John", 25);
        var student2 = new Student("John", 25);

        Console.WriteLine(a == b); // True
        Console.WriteLine(s1 == s2); // True
        Console.WriteLine(student1 == student2); // False

        var student3 = student1;
        Console.WriteLine(student1 == student3); // True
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
