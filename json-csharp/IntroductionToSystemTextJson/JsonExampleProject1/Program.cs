using System.Text.Json;
using System.Text.Json.Serialization;
using JsonExampleProject1;

SerializeExample();
await SerializeToFile();
DeserializeExample();
DeserializeWithJsonDocument();
SerializeWithOptions();
DeserializeWithOptions();

static void SerializeExample()
{
    var pets = new List<Pet>
    {
        new Pet { Type = "Cat", Name = "MooMoo", Age = 3.4 },
        new Pet { Type = "Squirrel", Name = "Sandy", Age = 7 }
    };

    var person = new Person
    {
        Name = "John",
        Age = 34,
        StateOfOrigin = "England",
        Pets = pets
    };

    Console.WriteLine(JsonSerializer.Serialize(person));
    Console.WriteLine(JsonSerializer.Serialize<Person>(person));
}

static async Task SerializeToFile()
{
    var pets = new List<Pet>
    {
        new Pet { Type = "Cat", Name = "MooMoo", Age = 3.4 },
        new Pet { Type = "Squirrel", Name = "Sandy", Age = 7 }
    };

    var person = new Person
    {
        Name = "John",
        Age = 34,
        StateOfOrigin = "England",
        Pets = pets
    };

    var fileName = "Person.json";

    await using (var stream = File.Create(fileName))
    {
        await JsonSerializer.SerializeAsync(stream, person);
    }

    Console.WriteLine(File.ReadAllText(fileName));
}

static void DeserializeExample()
{
    var jsonPerson = """
        {"Name":"John",
         "Age":34,
         "StateOfOrigin":"England",
         "Pets":
            [{"Type":"Cat","Name":"MooMoo","Age":3.4},
             {"Type":"Squirrel","Name":"Sandy","Age":7}]}
        """;

    var personObject = JsonSerializer.Deserialize<Person>(jsonPerson)!;

    Console.WriteLine($"Person's name: {personObject.Name}");
    Console.WriteLine($"Person's age: {personObject.Age}");
    Console.WriteLine($"Person's first pet's name: {personObject.Pets.First().Name}");
}

static void DeserializeWithJsonDocument()
{
    var unknownJsonStructure = """
        {"Product name":"Fork",
         "Price": "300$",
         "Categories":
            [{"Area":"Kitchen","Description":"Cooking Utensil"},
             {"Area":"Dining room","Description":"Dining Utensil"}]}
        """;

    using var unknownObject = JsonDocument.Parse(unknownJsonStructure);
    var productName = unknownObject.RootElement.GetProperty("Product name");

    Console.WriteLine($"Product name: {productName}");

    var categories = unknownObject.RootElement.GetProperty("Categories");

    Console.WriteLine("Categories: ");

    foreach (var category in categories.EnumerateArray())
    {
        Console.WriteLine(category.GetProperty("Area"));
    }
}

static void SerializeWithOptions()
{
    var pets = new List<Pet>
    {
        new Pet { Type = "Cat", Name = "MooMoo", Age = 3.4 },
        new Pet { Type = "Squirrel", Name = "Sandy", Age = 7 }
    };

    var person2 = new Person
    {
        Name = "John",
        Age = null,
        StateOfOrigin = "England",
        Pets = pets
    };

    var options = new JsonSerializerOptions
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    Console.WriteLine(JsonSerializer.Serialize(person2, options));
}

static void DeserializeWithOptions()
{
    var jsonPerson = """
        {"Name":"John",
         "Age":"34",
         "StateOfOrigin":"England",
         "Pets":
            [{"Type":"Cat","Name":"MooMoo","Age":"3.4"},
             {"Type":"Squirrel","Name":"Sandy","Age":7}]}
        """;

    var options = new JsonSerializerOptions
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    var personObject = JsonSerializer.Deserialize<Person>(jsonPerson, options)!;

    Console.WriteLine($"Person's age: {personObject.Age}");
    Console.WriteLine($"Person's first pet's age: {personObject.Pets.First().Age}");
}
