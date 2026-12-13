namespace JsonValidatorsTest;

public abstract class JsonValidatorsTestBase(IJsonValidator sut)
{
    private const string SimpleValidJson = """{ "name": "Sample Name", "age": 18 }""";

    private const string SimpleInvalidJson = """{ "name": "Sample Name" "age": 18 }""";

    protected IJsonValidator _sut = sut;

    [Fact]
    public virtual void WhenGivenValidJson_ThenIsValidReturnsTrue()
    {
        // Act
        var result = _sut.IsValid(SimpleValidJson);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public virtual void WhenGivenInvalidJson_ThenIsValidReturnsFalse()
    {
        // Act
        var result = _sut.IsValid(SimpleInvalidJson);

        // Assert
        Assert.False(result);
    }
}
