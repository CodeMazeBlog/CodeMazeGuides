namespace GenericListOfAnonymousTypes;

public class GenericListOfAnonymousTypesExamples
{
    public static List<string> GetNamesOfPeopleOlderThan30()
    {
        var people = new[]
        {
            new { Name = "Patrick", Age = 32 },
            new { Name = "Mary", Age = 25 },
            new { Name = "Marley", Age = 40 }
        }.ToList();

        people.Add(new { Name = "John", Age = 35 });

        return people
            .Where(p => p.Age > 30)
            .Select(p => p.Name)
            .ToList();
    }

    public static List<object> GenerateListOfAnonymousTypesUsingToList(object[] listItems)
    {
        var listOfAnonymous = listItems.ToList();

        return listOfAnonymous;
    }

    public static List<dynamic> GenerateListOfAnonymousTypesUsingDynamic(object[] listItems)
    {
        var anonymousObj = new List<dynamic>(listItems);

        return anonymousObj;
    }

    public static List<object> GenerateListOfAnonymousTypesUsingObject(object[] listItems)
    {
        var anonymousObj = new List<object>(listItems);

        return anonymousObj;
    }

    public static List<object> GenerateListOfAnonymousTypesUsingLINQ()
    {
        var anonymousObj = new[] {
            new { Name = "Patrick", Age = 32 },
            new { Name = "Mary", Age = 25 },
            new { Name = "Marley", Age = 40 }
        };

        var result = anonymousObj.Select(x => new { x.Name, x.Age });

        return new List<object>(result);
    }

    public static object[] GenerateRandomAnonymousObject()
    {
        var anonymousObj = new[] {
            new { Name = "Patrick", Age = 32 },
            new { Name = "Mary", Age = 25 },
            new { Name = "Marley", Age = 40 }
        };

        return anonymousObj;
    }

    public static List<(string Name, int Age)> GetPeopleAsTuples() =>
    [
        ("Patrick", 32),
        ("Mary", 25),
        ("Marley", 40)
    ];

    public static List<Person> GetPeopleAsRecords() =>
    [
        new("Patrick", 32),
        new("Mary", 25),
        new("Marley", 40)
    ];
}
