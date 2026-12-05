using System.Text.Json.Serialization;

namespace JsonExampleProject2;

public class Person
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("age")]
    public int? Age { get; set; }

    [JsonPropertyName("state of origin")]
    public string StateOfOrigin { get; set; } = string.Empty;

    [JsonPropertyName("pets")]
    public List<Pet> Pets { get; set; } = [];
}
