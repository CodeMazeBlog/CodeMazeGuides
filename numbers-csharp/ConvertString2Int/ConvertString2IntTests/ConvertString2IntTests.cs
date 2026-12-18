using System;
using System.Globalization;
using ConvertString2Int;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvertString2IntTests;

[TestClass]
public class ConvertString2IntTests
{
    [TestMethod]
    public void GivenString_WhenConvertedWithIntParse_ThenReturnInt()
    {
        var number = 3;
        var stringValue = "3";

        var numberConvertedFromString = int.Parse(stringValue);

        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringNotANumber_WhenConvertedWithIntParse_ThenThrowsFormatException()
    {
        var stringValue = "NotANumber";

        Assert.ThrowsExactly<FormatException>(() => int.Parse(stringValue));
    }

    [TestMethod]
    public void GivenNull_WhenConvertedWithIntParse_ThenThrowsArgumentNullException()
    {
        string? stringValue = null;

        Assert.ThrowsExactly<ArgumentNullException>(() => int.Parse(stringValue!));
    }

    [TestMethod]
    public void GivenStringAboveIntMaxValue_WhenConvertedWithIntParse_ThenThrowsOverflowException()
    {
        var stringValue = "2147483648";

        Assert.ThrowsExactly<OverflowException>(() => int.Parse(stringValue));
    }

    [TestMethod]
    public void GivenString3_WhenConvertedWithIntTryParse_ThenReturnInt()
    {
        var number = 3;
        var stringValue = "3";

        var converted = int.TryParse(stringValue, out var numberConvertedFromString);

        Assert.IsTrue(converted);
        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringNotANumber_WhenConvertedWithIntTryParse_ThenReturn0()
    {
        var number = 0;
        var stringValue = "NotANumber";

        var converted = int.TryParse(stringValue, out var numberConvertedFromString);

        Assert.IsFalse(converted);
        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringEmpty_WhenConvertedWithIntTryParse_ThenReturn0()
    {
        var number = 0;
        var stringValue = string.Empty;

        var converted = int.TryParse(stringValue, out var numberConvertedFromString);

        Assert.IsFalse(converted);
        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringAboveIntMaxValue_WhenConvertedWithIntTryParse_ThenReturnFalse()
    {
        var stringValue = "2147483648";

        var converted = int.TryParse(stringValue, out var numberConvertedFromString);

        Assert.IsFalse(converted);
        Assert.AreEqual(0, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenString_WhenConvertedWithConvertToInt32_ThenReturnInt()
    {
        var number = 3;
        var stringValue = "3";

        var numberConvertedFromString = Convert.ToInt32(stringValue);

        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenNull_WhenConvertedWithConvertToInt32_ThenReturn0()
    {
        var number = 0;
        string? stringValue = null;

        var numberConvertedFromString = Convert.ToInt32(stringValue);

        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringEmpty_WhenConvertedWithConvertToInt32_ThenThrowsFormatException()
    {
        var stringValue = string.Empty;

        Assert.ThrowsExactly<FormatException>(() => Convert.ToInt32(stringValue));
    }

    [TestMethod]
    public void GivenString_WhenConvertedWithCustomConvert_ThenReturnInt()
    {
        var number = 333;
        var stringValue = "333";

        var numberConvertedFromString = CustomConvert.Parse(stringValue);

        Assert.AreEqual(number, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenNegativeString_WhenConvertedWithCustomConvert_ThenReturnWrongNumber()
    {
        var numberConvertedFromString = CustomConvert.Parse("-7");

        Assert.AreEqual(-23, numberConvertedFromString);
    }

    [TestMethod]
    public void GivenStringWithThousandsSeparator_WhenParsedWithAllowThousands_ThenReturnInt()
    {
        var styles = NumberStyles.Integer | NumberStyles.AllowThousands;

        var fromUs = int.Parse("1,250", styles, CultureInfo.InvariantCulture);
        var fromGermany = int.Parse("1.250", styles, new CultureInfo("de-DE"));

        Assert.AreEqual(1250, fromUs);
        Assert.AreEqual(1250, fromGermany);
    }

    [TestMethod]
    public void GivenStringWithThousandsSeparator_WhenParsedWithDefaults_ThenThrowsFormatException()
    {
        Assert.ThrowsExactly<FormatException>(() => int.Parse("1,250", CultureInfo.InvariantCulture));
        Assert.ThrowsExactly<FormatException>(() => int.Parse("1.250", new CultureInfo("de-DE")));
    }
}
