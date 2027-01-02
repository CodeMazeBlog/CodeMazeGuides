using ConvertTitleCaseToCamelCase;
using System.Text.Json;

var inputs = new[]
{
    "Welcome to the Maze",
    "Welcome To The Maze",
    "WelcomeToTheMaze",
    "Welcome_To_The_Maze",
    "ISODate",
    "IOStream",
    "A Big Maze",
    "HTML5Parser",
    "helloWorld"
};

foreach (var x in inputs)
{
    Console.WriteLine($"{x} => {x.ToCamelCase()}");
}

Console.WriteLine(JsonNamingPolicy.CamelCase.ConvertName("ISODate"));
Console.WriteLine(JsonNamingPolicy.CamelCase.ConvertName("Welcome To The Maze"));
Console.WriteLine("WELCOME TO THE MAZE".ToCamelCaseWithPolicies());
