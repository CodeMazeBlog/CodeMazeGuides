namespace JsonValidatorsTest;

public class NewtonsoftJsonSchemaTests
{
    private readonly IJsonValidator _sut = new NewtonsoftJsonSchemaUseCase();

    [Fact]
    public void WhenGivenValidJson_ThenIsValidReturnsTrue()
    {
        // Arrange
        const string jsonString = "{'username': 'Sample Username', 'addresses': ['Street 1', 'Street 2']}";

        // Act
        var result = _sut.IsValid(jsonString);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void WhenGivenInvalidJson_ThenIsValidReturnsFalse()
    {
        // Arrange
        const string jsonString = "{'username': 'Sample Username', 'password': 'Sample Password'}";

        // Act
        var result = _sut.IsValid(jsonString);

        // Assert
        Assert.False(result);
    }
}
