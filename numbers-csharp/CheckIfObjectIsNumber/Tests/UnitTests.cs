using System.Numerics;
using Xunit;
using CheckIfObjectIsNumber;

namespace Tests;

public class UnitTests
{
    [Fact]
    public void GivenMultipleTypes_WhenCheckedWithEqualityOperator_ThenReturnsBoolean()
    {
        // Act 
        var checkIntIsTrue = Methods.CheckIfIntegerWithEqualityOperator(-15);
        var checkFloatIsFalse = Methods.CheckIfIntegerWithEqualityOperator(2.54f);
        var checkStringIsFalse = Methods.CheckIfIntegerWithEqualityOperator("123");

        // Assert
        Assert.True(checkIntIsTrue);
        Assert.False(checkFloatIsFalse);
        Assert.False(checkStringIsFalse);
    }

    [Fact]
    public void GivenMultipleTypes_WhenCheckedWithExplicitCast_ThenReturnsBoolean()
    {
        // Arrange
        var integerValue = -15;
        var floatValue = 2.54f;
        var doubleValue = -4.7513247659008d;
        var stringValue = "123";

        // Act & Assert
        Assert.True(Methods.CheckIfFloatWithExplicitCast(floatValue));
        Assert.False(Methods.CheckIfFloatWithExplicitCast(integerValue));
        Assert.False(Methods.CheckIfFloatWithExplicitCast(doubleValue));
        Assert.False(Methods.CheckIfFloatWithExplicitCast(stringValue));
    }

    [Fact]
    public void GivenMultipleTypes_WhenCheckedWithConvert_ThenReturnsBoolean()
    {
        // Arrange
        var negativeIntegerValue = -5;
        var integerValue = 0;
        var floatValue = -4.75f;
        var stringValue = "123";
        var doubleValue = double.MaxValue;
        var decimalValue = decimal.MaxValue;

        // Act
        var resultFromNegativeInteger = Methods.CheckIfShortUsingConvert(negativeIntegerValue);
        var resultFromInteger = Methods.CheckIfShortUsingConvert(integerValue);
        var resultFromFloat = Methods.CheckIfShortUsingConvert(floatValue);
        var resultFromString = Methods.CheckIfShortUsingConvert(stringValue);

        // Assert
        Assert.True(resultFromNegativeInteger);
        Assert.True(resultFromInteger);
        Assert.True(resultFromFloat);
        Assert.True(resultFromString);
        Assert.False(Methods.CheckIfShortUsingConvert(doubleValue));
        Assert.False(Methods.CheckIfShortUsingConvert(decimalValue));
        Assert.False(Methods.CheckIfShortUsingConvert(new List<int>()));
        Assert.True(Methods.CheckIfShortUsingConvert(true));
    }

    [Fact]
    public void GivenMultipleTypes_WhenComparedWithIsOperator_ThenReturnsBoolean()
    {
        // Arrange
        var integerValue = -15;
        var floatValue = 2.54f;
        var doubleValue = -4.24708d;
        var stringValue = "123";

        // Act & Assert
        Assert.True(Methods.CheckIfFloatWithIsOperator(floatValue));
        Assert.False(Methods.CheckIfFloatWithIsOperator(integerValue));
        Assert.False(Methods.CheckIfFloatWithIsOperator(doubleValue));
        Assert.False(Methods.CheckIfFloatWithIsOperator(stringValue));
    }

    [Fact]
    public void GivenMultipleTypes_WhenConvertToIntegerWithAsOperator_ThenReturnsBoolean()
    {
        // Arrange
        var integerValue = -15;
        var floatValue = 2.54f;
        var doubleValue = -4.24708d;
        var stringValue = "123";
        var charactersValue = "test";

        // Act & Assert
        Assert.True(Methods.CheckIfIntWithAsOperator(integerValue));
        Assert.False(Methods.CheckIfIntWithAsOperator(floatValue));
        Assert.False(Methods.CheckIfIntWithAsOperator(doubleValue));
        Assert.False(Methods.CheckIfIntWithAsOperator(stringValue));
        Assert.False(Methods.CheckIfIntWithAsOperator(charactersValue));
    }

    [Fact]
    public void GivenMultipleTypes_WhenCheckIfNumberWithExtensionMethod_ThenReturnsBoolean()
    {
        // Arrange
        var shortValue = -15;
        var floatValue = 2.54f;
        var doubleValue = -4.24708d;
        var stringValue = "123";
        var charactersValue = "test";
        var listIntegers = new List<int> { 0, 9, 8, -2 };

        // Act & Assert
        Assert.True(shortValue.IsNumber());
        Assert.True(floatValue.IsNumber());
        Assert.True(doubleValue.IsNumber());
        Assert.False(stringValue.IsNumber());
        Assert.False(charactersValue.IsNumber());
        Assert.False(listIntegers.IsNumber());
    }

    [Fact]
    public void GivenNumberTypes_WhenCheckIfNumberWithGenericMethod_ThenReturnsBoolean()
    {
        // Arrange
        short shortValue = -51;
        var floatValue = 41.2f;
        var doubleValue = -4.2;

        // Act & Assert
        Assert.True(Methods.IsNumber<short>(shortValue));
        Assert.True(Methods.IsNumber<float>(floatValue));
        Assert.True(Methods.IsNumber<double>(doubleValue));
    }

    [Fact]
    public void GivenAValueOfAnotherNumericType_WhenCheckedWithGenericMethod_ThenReturnsFalse()
    {
        Assert.False(Methods.IsNumber<double>(5));
    }

    [Fact]
    public void GivenMultipleTypes_WhenCheckedForINumber_ThenReturnsBoolean()
    {
        Assert.True(Methods.ImplementsINumber(5));
        Assert.True(Methods.ImplementsINumber(5.0));
        Assert.True(Methods.ImplementsINumber(5m));
        Assert.True(Methods.ImplementsINumber(new BigInteger(5)));
        Assert.True(Methods.ImplementsINumber('A'));
        Assert.False(Methods.ImplementsINumber(true));
        Assert.False(Methods.ImplementsINumber("123"));
        Assert.False(Methods.ImplementsINumber(null));
    }
}