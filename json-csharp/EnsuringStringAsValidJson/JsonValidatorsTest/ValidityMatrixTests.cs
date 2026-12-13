namespace JsonValidatorsTest;

// Pins every cell of the article's table "Same String, Different Answers: What Each JSON Check Accepts".
public class ValidityMatrixTests
{
    private static readonly Dictionary<string, IJsonValidator> Validators = new()
    {
        ["JObject"] = new NewtonsoftUseCase(),
        ["JTokenJArray"] = new JTokenJArrayUseCase(),
        ["JsonDocument"] = new SystemTextJsonUseCase(),
        ["Regex"] = new RegularExpressionsUseCase(),
    };

    [Theory]
    [InlineData("""{ "name": "Sample Name", "age": 18 }""", true, true, true, true)]
    [InlineData("""{ "name": "Sample Name" "age": 18 }""", false, false, false, true)]
    [InlineData("""[1, 2, 3]""", false, true, true, false)]
    [InlineData("123", false, false, true, false)]
    [InlineData("\"hello\"", false, false, true, false)]
    [InlineData("null", false, false, true, false)]
    [InlineData("{ 'name': 'Sample Name' }", true, true, false, true)]
    [InlineData("""{ "name": "Sample Name", }""", true, true, false, true)]
    [InlineData("""{ name: "Sample Name" }""", true, true, false, true)]
    [InlineData("""{ "name": "Sample Name" } // note""", true, false, false, true)]
    [InlineData("""{ "name": "Sample Name" } extra""", false, false, false, true)]
    [InlineData("""  { "name": "Sample Name" }""", true, false, true, true)]
    [InlineData("hello { } world", false, false, false, true)]
    [InlineData("", false, false, false, false)]
    public void EachValidator_GivesTheDocumentedAnswer(
        string input, bool jObject, bool jTokenJArray, bool jsonDocument, bool regex)
    {
        Assert.Equal(jObject, Validators["JObject"].IsValid(input));
        Assert.Equal(jTokenJArray, Validators["JTokenJArray"].IsValid(input));
        Assert.Equal(jsonDocument, Validators["JsonDocument"].IsValid(input));
        Assert.Equal(regex, Validators["Regex"].IsValid(input));
    }
}
