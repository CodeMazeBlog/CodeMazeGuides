using System.Runtime.CompilerServices;

namespace Patterns;

public class Program
{
    public static void Main()
    {
        var message = MatchTypePattern(new Cat());
        Console.WriteLine(message);

        object something = new Cat();

        if (something is Animal animal)
        {
            Console.WriteLine(animal.Name);
        }

        var name = MatchConstantPattern("Bark");
        Console.WriteLine(name);

        Console.WriteLine(MatchRelationalPattern(1));

        int? numberOfAnimals = 1;

        if (numberOfAnimals is not null)
        {
            Console.WriteLine(MatchRelationalPattern(numberOfAnimals.Value));
        }

        Console.WriteLine(MatchLogicalPattern(20));
        Console.WriteLine(MatchPropertyPattern(new Dog()));
        Console.WriteLine(MatchPositionalPattern(50, 10000));

        var kennel = new Kennel("Oslo", 12);
        Console.WriteLine(kennel is (_, > 10));

        var cloned = MatchVarPattern(new Dog());
        Console.WriteLine(cloned);

        Console.WriteLine(MatchListPattern(["Cat", "Dog", "Horse"]));
        Console.WriteLine("Bark" is ['B', .., 'k']);

        try
        {
            Console.WriteLine(MatchWithoutNullArm(null));
        }
        catch (SwitchExpressionException)
        {
            Console.WriteLine("No arm matched the value");
        }

        Console.WriteLine(DescribeVisit(new Vaccination("Rex", "rabies")));
    }

    public static string MatchTypePattern(Animal? animal) => animal switch
    {
        Cat => "Meow",
        Dog => "Bark",
        null => "Please Provide A Non-Null Animal Object!",
        _ => $"Unknown Animal {animal.GetType().Name}!"
    };

    public static string MatchConstantPattern(string? animalMessage) => animalMessage switch
    {
        "Meow" => "Cat",
        "Bark" => "Dog",
        null => "Please Provide A Non-Null Message!",
        _ => $"Unknown Animal Message {animalMessage}!"
    };

    public static string MatchRelationalPattern(int animalCount) => animalCount switch
    {
        < 1000 => "Less than one thousand animals",
        >= 1000 => "Greater than or equal to one thousand animals"
    };

    public static string MatchLogicalPattern(int animalAge) => animalAge switch
    {
        0 or (> 0 and < 5) => "Baby animal",
        >= 5 and <= 13 => "Child animal",
        > 13 and < 20 => "Teenage animal",
        >= 20 and < 60 => "Adult animal",
        >= 60 => "Senior animal",
        _ => "Unborn animal"
    };

    public static bool MatchPropertyPattern(Animal? animal) => animal is
    {
        Name: "Dog" or "Wolf", Description: "furry animal with tail and paws", Cloned: false
    };

    public static string MatchPositionalPattern(int animalAge, int animalWeight) => (animalAge, animalWeight) switch
    {
        (<= 20, <= 50) => "Healthy young animal weight",
        (<= 20, > 50) => "Unhealthy young animal weight",
        (>= 21, <= 100) => "Healthy adult animal weight",
        (>= 21, > 100) => "Unhealthy adult animal weight"
    };

    public static bool MatchVarPattern(Animal animal) =>
        animal.CreateClone() is var clone
        && clone.Clone
        && animal.Cloned
        && animal.GetType() == clone.GetType();

    public static string MatchListPattern(string[] animals) => animals switch
    {
        [] => "No animals",
        [var only] => $"Only a {only}",
        ["Dog", ..] => "The dog goes first",
        [var first, .., var last] => $"From {first} to {last}"
    };

    public static string MatchWithoutNullArm(int? animalCount) => animalCount switch
    {
        < 1000 => "Less than one thousand animals",
        >= 1000 => "Greater than or equal to one thousand animals"
    };

    public static string DescribeVisit(Visit visit) => visit switch
    {
        Checkup checkup => $"Checkup for {checkup.AnimalName}",
        Vaccination vaccination => $"{vaccination.AnimalName} gets a {vaccination.Vaccine} shot"
    };
}
