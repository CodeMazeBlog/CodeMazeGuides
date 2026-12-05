using System.Text.Json;
using System.Text.Json.Serialization;
using JsonExampleProject1;

namespace IntroductionToSystemTextJson.Tests;

public class ConsoleExampleTests
{
    private static Person CreatePerson(int? age) => new()
    {
        Name = "John",
        Age = age,
        StateOfOrigin = "England",
        Pets =
        [
            new Pet { Type = "Cat", Name = "MooMoo", Age = 3.4 },
            new Pet { Type = "Squirrel", Name = "Sandy", Age = 7 }
        ]
    };

    [Fact]
    public void WhenSerializingWithDefaults_ThenOutputIsCompactAndKeepsPropertyNames()
    {
        var json = JsonSerializer.Serialize(CreatePerson(34));

        Assert.Equal(
            """{"Name":"John","Age":34,"StateOfOrigin":"England","Pets":[{"Type":"Cat","Name":"MooMoo","Age":3.4},{"Type":"Squirrel","Name":"Sandy","Age":7}]}""",
            json);
    }

    [Fact]
    public void WhenWritingNullIsSet_ThenNullAgeIsLeftOut()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        var json = JsonSerializer.Serialize(CreatePerson(null), options);

        Assert.DoesNotContain("\"Age\": null", json);
        Assert.Contains("\"Age\": 3.4", json);
        Assert.Contains(Environment.NewLine + "  \"Name\": \"John\"", json);
    }

    [Fact]
    public void WhenNumbersAreQuoted_ThenAllowReadingFromStringReadsThem()
    {
        var json = """{"Name":"John","Age":"34","Pets":[{"Age":"3.4"}]}""";
        var options = new JsonSerializerOptions
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        var person = JsonSerializer.Deserialize<Person>(json, options)!;

        Assert.Equal(34, person.Age);
        Assert.Equal(3.4, person.Pets[0].Age);
    }

    [Fact]
    public void WhenNumbersAreQuotedAndOptionsAreDefault_ThenDeserializeThrows()
    {
        var json = """{"Name":"John","Age":"34"}""";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Person>(json));
    }

    [Fact]
    public void WhenUsingWebDefaults_ThenQuotedNumbersAndCamelCaseNamesAreRead()
    {
        var json = """{"name":"John","age":"34"}""";

        var person = JsonSerializer.Deserialize<Person>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        Assert.Equal("John", person.Name);
        Assert.Equal(34, person.Age);
    }

    [Fact]
    public void WhenParsingWithJsonDocument_ThenPropertiesAreReadWithoutAClass()
    {
        using var document = JsonDocument.Parse(
            """{"Product name":"Fork","Categories":[{"Area":"Kitchen"},{"Area":"Dining room"}]}""");

        var areas = document.RootElement.GetProperty("Categories")
            .EnumerateArray()
            .Select(c => c.GetProperty("Area").GetString())
            .ToList();

        Assert.Equal("Fork", document.RootElement.GetProperty("Product name").GetString());
        Assert.Equal(["Kitchen", "Dining room"], areas);
    }

    [Fact]
    public async Task WhenSerializingToAStream_ThenStreamHoldsTheSameJson()
    {
        using var stream = new MemoryStream();

        await JsonSerializer.SerializeAsync(stream, CreatePerson(34));

        Assert.Equal(JsonSerializer.Serialize(CreatePerson(34)), System.Text.Encoding.UTF8.GetString(stream.ToArray()));
    }
}
