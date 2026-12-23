using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace HowToGetFormattedJson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var json = """{"name":"Rex","breed":"German Shepherd","toys":["Bone"]}""";

            Console.WriteLine(JsonFormatter.Format(json));

            var visit = """{"owner":"Zoë","weight":32.50,"nextVisit":"2027-03-15T09:30:00.000Z"}""";

            Console.WriteLine(JsonFormatter.Format(visit));
            Console.WriteLine(JsonNetFormatter.Format(visit));
            Console.WriteLine(JsonNetFormatter.FormatKeepingValues(visit));

            Console.WriteLine(JsonFormatter.FormatWithFourSpaces(json));
            Console.WriteLine(JsonNetFormatter.FormatWithFourSpaces(json));

            var rex = new Dog
            {
                Name = "Rex",
                Breed = "German Shepherd",
                Age = 3,
                FavoriteToys = new List<string> { "Bone" },
                FavoriteFoods = new List<string> { "Beef", "Chicken" }
            };

            Console.WriteLine(rex);

            var felix = new Cat
            {
                Name = "Felix",
                Breed = "Bengal",
                Age = 1,
                FavoriteToys = new List<string> { "Wool Ball", "Electric Mouse" },
                FavoriteFoods = new List<string> { "Chicken", "Fish" }
            };

            Console.WriteLine(felix);
            
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            Console.WriteLine(JsonConvert.SerializeObject(rex));
            Console.WriteLine(JsonConvert.SerializeObject(felix));
        }
    }
}
