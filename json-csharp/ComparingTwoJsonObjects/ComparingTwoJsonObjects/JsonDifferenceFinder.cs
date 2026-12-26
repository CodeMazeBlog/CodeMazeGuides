using System.Text.Json.Nodes;

namespace ComparingTwoJsonObjects;

public static class JsonDifferenceFinder
{
    public static IEnumerable<string> FindDifferences(JsonNode? first, JsonNode? second, string path = "$")
    {
        if (first is JsonObject firstObject && second is JsonObject secondObject)
        {
            return firstObject.Select(p => p.Key)
                .Union(secondObject.Select(p => p.Key))
                .SelectMany(name => firstObject.ContainsKey(name) && secondObject.ContainsKey(name)
                    ? FindDifferences(firstObject[name], secondObject[name], $"{path}.{name}")
                    : [$"{path}.{name}"]);
        }

        return JsonNode.DeepEquals(first, second) ? [] : [path];
    }
}
