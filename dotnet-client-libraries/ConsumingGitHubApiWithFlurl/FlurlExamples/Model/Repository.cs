using System.Text.Json.Serialization;

namespace FlurlExamples.Model;

public class Repository
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("full_name")]
    public string? FullName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("html_url")]
    public string? Url { get; set; }

    [JsonPropertyName("private")]
    public bool Private { get; set; }
}
