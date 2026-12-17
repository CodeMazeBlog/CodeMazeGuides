namespace ConvertHexaDecimalToDecimalTests;

[TestClass]
public class ConversionExamplesUnitTests
{
    private const string hexVal = "7FFFFFFF";
    private const int decimalVal = int.MaxValue;
    private readonly ConversionExamples _conversionExamples = new();
    
    [TestMethod]
    public void GivenADecimalValue_WhenDecimalToHexUsingToStringInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.DecimalToHexUsingToString(decimalVal);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual(hexVal, result);
    }

    [TestMethod]
    public void GivenADecimalValue_WhenDecimalToHexUsingStringFormatInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.DecimalToHexUsingStringFormat(decimalVal);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual(hexVal, result);
    }

    [TestMethod]
    public void GivenADecimalValue_WhenDecimalToHexUsingBitwiseMethodInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.DecimalToHexUsingBitwiseMethod(decimalVal);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual(hexVal, result);
    }

    [TestMethod]
    public void GivenANegativeDecimalValue_WhenDecimalToHexUsingBitwiseMethodInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.DecimalToHexUsingBitwiseMethod(int.MinValue);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual(int.MinValue.ToString("X"), result);
    }

    [TestMethod]
    public void GivenAHexadecimalValue_WhenHexToDecimalUsingParseInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.HexToDecimalUsingParse(hexVal);

        Assert.IsInstanceOfType(result, typeof(int));
        Assert.AreEqual(decimalVal, result);
    }

    [TestMethod]
    public void GivenAHexadecimalValue_WhenHexToDecimalUsingConvertInvoked_VerifyAccurateConversion()
    {
        var result = _conversionExamples.HexToDecimalUsingConvert(hexVal);

        Assert.IsInstanceOfType(result, typeof(int));
        Assert.AreEqual(decimalVal, result);
    }

    [TestMethod]
    public void GivenInvalidHexadecimalValue_WhenHexToDecimalUsingParseInvoked_VerifyAccurateConversion()
    {
        var invalidHex = "wxyz";

        Assert.ThrowsExactly<FormatException>(() => _conversionExamples.HexToDecimalUsingParse(invalidHex));
    }

    [TestMethod]
    public void GivenInvalidHexadecimalValue_WhenHexToDecimalUsingConvertInvoked_VerifyAccurateConversion()
    {
        var invalidHex = "wxyz";

        Assert.ThrowsExactly<FormatException>(() => _conversionExamples.HexToDecimalUsingConvert(invalidHex));
    }

    [TestMethod]
    public void GivenANullValue_WhenHexToDecimalUsingConvertInvoked_VerifyReturnsZero()
    {
        string? nullValue = null;

        var result = _conversionExamples.HexToDecimalUsingConvert(nullValue!);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void GivenAHexValueWith0xPrefix_WhenConverted_VerifyOnlyConvertAcceptsIt()
    {
        Assert.AreEqual(26, _conversionExamples.HexToDecimalUsingConvert("0x1A"));
        Assert.ThrowsExactly<FormatException>(() => _conversionExamples.HexToDecimalUsingParse("0x1A"));
    }

    [TestMethod]
    public void GivenANegativeDecimalValue_WhenConvertedToHexAndBack_VerifyTwosComplement()
    {
        Assert.AreEqual("FFFFFFFF", _conversionExamples.DecimalToHexUsingToString(-1));
        Assert.AreEqual(-1, _conversionExamples.HexToDecimalUsingParse("FFFFFFFF"));
        Assert.AreEqual(4294967295u, uint.Parse("FFFFFFFF", System.Globalization.NumberStyles.HexNumber));
    }
}