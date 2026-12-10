namespace JsonValidatorsTest;

public class JsonSchemaTests() : JsonValidatorsTestBase(new JsonSchemaUseCase())
{
    [Theory]
    [InlineData("""{ "age": 18 }""")]
    [InlineData("""{ "name": "Sample Name" }""")]
    [InlineData("123")]
    public void WhenGivenJsonThatBreaksTheSchema_ThenIsValidReturnsFalse(string jsonString)
    {
        // Act
        var result = _sut.IsValid(jsonString);

        // Assert
        Assert.False(result);
    }
}
