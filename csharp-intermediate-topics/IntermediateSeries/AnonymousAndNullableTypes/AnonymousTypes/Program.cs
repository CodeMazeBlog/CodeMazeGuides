namespace AnonymousTypes;

class Program
{
    static void Main(string[] args)
    {
        var myAnonymousObj = new { Name = "John", Age = 32 };
        Console.WriteLine($"The name of myAnonymousObj is {myAnonymousObj.Name}, the age is {myAnonymousObj.Age}");

        var number = 15; //the number is of type int
        var word = "example"; //the word is of type string
        var money = 987.32; //the money is of type double
        Console.WriteLine($"{number} {word} {money}");
    }
}
