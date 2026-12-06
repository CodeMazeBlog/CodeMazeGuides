using System.Text.Json.Serialization;

namespace JsonExampleProject2;

public class Pet
{
    public string Type { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public double Age { get; set; }
}
