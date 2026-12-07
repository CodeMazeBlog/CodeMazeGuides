using System.Net;
using UsingWhenInExceptionHandlingInCsharp;

if (args.Length > 0 && args[0] == "filters")
{
    Console.WriteLine(FilterBehavior.ReadIntFormatMessage("1One"));
    Console.WriteLine(FilterBehavior.HandleNotFound(HttpStatusCode.NotFound));

    foreach (var line in FilterBehavior.CompareStacks())
    {
        Console.WriteLine(line);
    }

    foreach (var line in FilterBehavior.LogWithoutCatching())
    {
        Console.WriteLine(line);
    }

    foreach (var line in FilterBehavior.FilterThatThrows())
    {
        Console.WriteLine(line);
    }

    return;
}

Application.Interface();
