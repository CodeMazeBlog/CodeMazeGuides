using GenericListOfAnonymousTypes;

Console.WriteLine(string.Join(", ", GenericListOfAnonymousTypesExamples.GetNamesOfPeopleOlderThan30()));

var dynamicList = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingDynamic(
    GenericListOfAnonymousTypesExamples.GenerateRandomAnonymousObject());

Console.WriteLine(dynamicList[1].Name);

var people = GenericMethod.CreateGenericList(new[]
{
    new { Name = "Patrick", Age = 32 },
    new { Name = "Mary", Age = 25 },
    new { Name = "Marley", Age = 40 }
});

Console.WriteLine($"{people[0].Name} is {people[0].Age}");
