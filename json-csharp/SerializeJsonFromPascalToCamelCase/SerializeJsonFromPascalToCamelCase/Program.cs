using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using SerializeJsonFromPascalToCamelCase;
using SerializeJsonFromPascalToCamelCase.Models;

var houseInput = new House
{
    SizeInSqft = 1000,
    NoOfRooms = 2,
    OtherDetails = JObject.FromObject(new Measurement
    {
        Width = 50,
        Length = 100
    })
};

var settings = new JsonSerializerSettings
{
    ContractResolver = new CamelCasePropertyNamesContractResolver(),
    Formatting = Formatting.Indented
};

var result = JsonConvert.SerializeObject(houseInput, settings);

Console.WriteLine(result);

var convertedHouse = FormatJson.ConvertToCamel(JObject.FromObject(houseInput));
result = JsonConvert.SerializeObject(convertedHouse, Formatting.Indented);

Console.WriteLine(result);

var camelCaseDetails = JObject.FromObject(
    new Measurement { Width = 50, Length = 100 },
    JsonSerializer.Create(settings));

Console.WriteLine(camelCaseDetails.ToString(Formatting.None));

var createdBefore = JObject.FromObject(new Measurement { Width = 50, Length = 100 });

JsonConvert.DefaultSettings = () => new JsonSerializerSettings
{
    ContractResolver = new CamelCasePropertyNamesContractResolver()
};

var createdAfter = JObject.FromObject(new Measurement { Width = 50, Length = 100 });
var parsedAfter = JObject.Parse("""{"Width":50,"Length":100}""");

Console.WriteLine($"Created before: {JsonConvert.SerializeObject(createdBefore)}");
Console.WriteLine($"Created after:  {JsonConvert.SerializeObject(createdAfter)}");
Console.WriteLine($"Parsed after:   {JsonConvert.SerializeObject(parsedAfter)}");
