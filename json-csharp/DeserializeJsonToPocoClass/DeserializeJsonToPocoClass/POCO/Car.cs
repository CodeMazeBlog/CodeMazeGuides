using System.Text.Json.Serialization;

namespace DeserializeJsonToPocoClass.POCO;

public class Car
{
    [JsonPropertyName("make")]
    public string? Make { get; set; }

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("features")]
    public IEnumerable<string>? Features { get; set; }
}
