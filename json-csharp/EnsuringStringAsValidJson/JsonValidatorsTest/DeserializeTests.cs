namespace JsonValidatorsTest;

public class DeserializeTests() : JsonValidatorsTestBase(new DeserializeUseCase())
{
    [Fact]
    public void WhenGivenJsonThatBreaksTheSchema_ThenIsValidReturnsFalse()
    {
        // Act
        var result = _sut.IsValid("""{ "name": 42, "age": 18 }""");

        // Assert
        Assert.False(result);
    }
}
