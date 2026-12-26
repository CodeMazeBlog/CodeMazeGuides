using System.Text.Json.Nodes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ComparingTwoJsonObjects;

public class JsonComparison
{
    public string PlainJsonString { get; set; }
    public string SecondPlainJsonString { get; set; }
    public string NestedJsonString { get; set; }

    public JsonComparison()
    {
        var testData = new TestData();
        PlainJsonString = testData.GeneratePlainJsonString();
        SecondPlainJsonString = testData.GeneratePlainJsonString();
        NestedJsonString = testData.GenerateNestedJsonString();
    }

    private static Dictionary<string, string> CreateResult(bool arePlainObjectsEqual, bool isPlainAndNestedObjectEqual)
    {
        return new Dictionary<string, string>
        {
            ["Plain Objects Result"] =
                $"The plain JSON objects are {(arePlainObjectsEqual ? "equal" : "not equal")}",
            ["Nested Objects Result"] =
                $"The plain and nested JSON objects are {(isPlainAndNestedObjectEqual ? "equal" : "not equal")}"
        };
    }

    public Dictionary<string, string> CompareJsonObjectsUsingJsonNode()
    {
        var plainJsonNode = JsonNode.Parse(PlainJsonString);
        var secondJsonNode = JsonNode.Parse(SecondPlainJsonString);
        var nestedJsonNode = JsonNode.Parse(NestedJsonString);

        var arePlainObjectsEqual = JsonNode.DeepEquals(plainJsonNode, secondJsonNode);
        var isPlainAndNestedObjectEqual = JsonNode.DeepEquals(secondJsonNode, nestedJsonNode);

        return CreateResult(arePlainObjectsEqual, isPlainAndNestedObjectEqual);
    }

    public Dictionary<string, string> CompareJsonObjectsUsingDeepEquals()
    {
        var plainJsonObject = JToken.Parse(PlainJsonString);
        var secondJsonObject = JToken.Parse(SecondPlainJsonString);
        var nestedJsonObject = JToken.Parse(NestedJsonString);

        var arePlainObjectsEqual = JToken.DeepEquals(plainJsonObject, secondJsonObject);
        var isPlainAndNestedObjectEqual = JToken.DeepEquals(secondJsonObject, nestedJsonObject);

        return CreateResult(arePlainObjectsEqual, isPlainAndNestedObjectEqual);
    }

    public Dictionary<string, string> CompareDeserializedJsonObjects()
    {
        var car1 = JsonConvert.DeserializeObject<Car>(PlainJsonString);
        var car2 = JsonConvert.DeserializeObject<Car>(SecondPlainJsonString);
        var car3 = JsonConvert.DeserializeObject<Car>(NestedJsonString);

        return CreateResult(Equals(car1, car2), Equals(car1, car3));
    }

    public Dictionary<string, string> CompareJsonObjectsUsingLinq()
    {
        var car1 = JObject.Parse(PlainJsonString);
        var car2 = JObject.Parse(SecondPlainJsonString);
        var car3 = JObject.Parse(NestedJsonString);

        var arePlainObjectsEqual = HaveSameProperties(car1, car2);
        var isPlainAndNestedObjectEqual = HaveSameProperties(car1, car3);

        return CreateResult(arePlainObjectsEqual, isPlainAndNestedObjectEqual);
    }

    public static bool HaveSameProperties(JObject first, JObject second)
    {
        return first.Count == second.Count
            && first.Properties().All(p => JToken.DeepEquals(p.Value, second[p.Name]));
    }
}