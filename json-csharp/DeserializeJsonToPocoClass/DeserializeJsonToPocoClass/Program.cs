using System.Text.Json;
using DeserializeJsonToPocoClass.POCO;
using NewtonsoftJson = Newtonsoft.Json;

namespace DeserializeJsonToPocoClass;

public class Program
{
    public static Car? DeserializedJsonCar { get; set; }

    public static Car? NewtonsoftDeserializedJsonCar { get; set; }

    public static void Main()
    {
        // Read JSON file. This could also be a DB or API response.
        var jsonStr = File.ReadAllText("JSON/HondaCivic.json");

        // Deserialize to get an object of type Car
        DeserializedJsonCar = JsonSerializer.Deserialize<Car>(jsonStr);

        Console.WriteLine($"{DeserializedJsonCar?.Make} {DeserializedJsonCar?.Model}, {DeserializedJsonCar?.Year}");

        NewtonsoftDeserializedJsonCar = NewtonsoftJson.JsonConvert.DeserializeObject<Car>(jsonStr);

        Console.WriteLine($"{NewtonsoftDeserializedJsonCar?.Make} {NewtonsoftDeserializedJsonCar?.Model}, {NewtonsoftDeserializedJsonCar?.Year}");

        // The "model" key is missing
        const string incompleteJson = """{ "make": "Honda", "year": 2015 }""";

        var incompleteCar = JsonSerializer.Deserialize<Car>(incompleteJson);

        Console.WriteLine($"Model is null: {incompleteCar?.Model is null}");

        try
        {
            JsonSerializer.Deserialize<StrictCar>(incompleteJson, JsonSerializerOptions.Web);
        }
        catch (JsonException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
