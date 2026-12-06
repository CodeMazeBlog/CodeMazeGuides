using DeserializeComplexJSONObject.JsonFiles;
using DeserializeComplexJSONObject.POCO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeserializeComplexJSONObject
{
    public class Program
    {
        private static readonly MicrosoftDeserializer _microsoftDeserializer = new();
        private static readonly NewtonsoftDeserializer _newtonsoftDeserializer = new();
        public static int OutputResult = 0;

        public static void Main(string[] args)
        {
            Console.WriteLine("-------------------- Deserializing complex JSON object");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine();

            Console.WriteLine("---------- Reading JSON file");
            var json = ReadJsonFile();

            Console.WriteLine();

            Console.WriteLine("---------- Deserialize using Generic System.Text.Json");
            var companyGenericSystemText = _microsoftDeserializer.DeserializeUsingGenericSystemTextJson(json);

            Console.WriteLine("---------- Deserialize using System.Text.Json");
            var companySystemText = _microsoftDeserializer.DeserializeUsingSystemTextJson(json);

            Console.WriteLine();

            Console.WriteLine("---------- Deserialize using Newtonsoft.Json");
            var companyNewtonsoftJson = _newtonsoftDeserializer.DeserializeUsingGenericNewtonsoftJson(json);

            Console.WriteLine();

            Console.WriteLine("---------- Deserialize a JSON that does not match our classes");
            const string mismatchedJson = """{ "employees": [ { "fullName": "John Doe", "anualSalary": "100000" } ] }""";

            try
            {
                JsonSerializer.Deserialize<Company>(mismatchedJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                Console.WriteLine(ex.Message);
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            var company = JsonSerializer.Deserialize<Company>(mismatchedJson, options);
            Console.WriteLine(company?.Employees?[0].AnualSalary);

            Console.WriteLine("End of execution");

            OutputResult = 1;
        }

        public static string ReadJsonFile()
        {
            return JsonComplexObject.Json;
        }
    }
}