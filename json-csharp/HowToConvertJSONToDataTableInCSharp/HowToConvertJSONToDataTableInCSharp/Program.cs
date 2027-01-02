using BenchmarkDotNet.Running;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;

namespace HowToConvertJSONToDataTableInCSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var scores = """
                [{"FirstName":"Conrad","Score":90},
                 {"FirstName":"Ana","Score":90.75}]
                """;

            var dataTable = ConvertMethods.UseNewtonsoftJson(scores);

            Console.WriteLine(dataTable!.Rows[1]["Score"]);

            var scoreTable = JsonConvert.DeserializeObject<ScoreTable>(scores);

            Console.WriteLine(scoreTable!.Rows[1]["Score"]);

            var response = """{"students":[{"FirstName":"Conrad","BirthYear":1995}]}""";

            var students = JObject.Parse(response)["students"]!.ToObject<DataTable>();

            Console.WriteLine(students!.Rows[0]["FirstName"]);

            BenchmarkRunner.Run<ConvertMethodsBenchMark>();
        }
    }
}