using System.Text.Json.Serialization;

namespace FlurlExamples.Model;

public class GitHubError
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
