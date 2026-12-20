using Microsoft.VisualStudio.TestTools.UnitTesting;
using UsingVariablesInsideStrings;

namespace Test;

[TestClass]
public class UsingVariablesInsideStringsUnitTest
{
    [TestMethod]
    public void WhenConcatenatingString_ThenCorrectOutput()
    {
        var myNumber = 5;
        var myText = "My number is " + myNumber + " but I can count way more";

        Assert.AreEqual("My number is 5 but I can count way more", myText);
    }

    [TestMethod]
    public void WhenConcatenatingStringWithClass_ThenCorrectOutput()
    {
        var number = new MyClass(3);
        var numberText1 = "My number is " + number;
        var numberText2 = "My number is " + number.ToString();

        Assert.AreEqual("My number is 3", numberText1);
        Assert.AreEqual("My number is 3", numberText2);
    }

    [TestMethod]
    public void WhenUsingStringFormat_ThenCorrectOutput()
    {
        var apples = 10;
        var bananas = 6;

        var myString = string.Format("I have {0} apples, {1} bananas and {2} pears", apples, bananas, 3);

        Assert.AreEqual("I have 10 apples, 6 bananas and 3 pears", myString);
    }

    [TestMethod]
    public void WhenUsingMixedStringFormat_ThenCorrectOutput()
    {
        var apples = 10;
        var pears = 6;

        var myString = string.Format("I have {0} apples, {2} bananas and {1} pears. Did I mention I have {2} bananas?", apples, pears, 3);

        Assert.AreEqual("I have 10 apples, 3 bananas and 6 pears. Did I mention I have 3 bananas?", myString);
    }

    [TestMethod]
    public void WhenUsingStringInterpolation_ThenCorrectOutput()
    {
        var myApples = 2;
        var myPears = 5;
        var myBananas = 10;

        string myString = $"I have {myApples} apples, {myPears} pears and {(myApples > 2 ? myBananas : myBananas + 5)} bananas";

        Assert.AreEqual("I have 2 apples, 5 pears and 15 bananas", myString);
    }

    [TestMethod]
    public void WhenUsingStringInterpolationWithEscapeBracket_ThenCorrectOutput()
    {
        var word = "too";
        var myString = $"{{I am just a regular string}}! This other string is {word}.";

        Assert.AreEqual("{I am just a regular string}! This other string is too.", myString);
    }

    [TestMethod]
    public void WhenUsingInterpolatedRawStringLiteral_ThenCorrectOutput()
    {
        var fruit = "apples";
        var count = 3;

        var shoppingNote = $"""
            Shopping list:
              - {count} "{fruit}"
              - {count * 2} pears
            """;

        Assert.AreEqual("Shopping list:\n  - 3 \"apples\"\n  - 6 pears", shoppingNote.ReplaceLineEndings("\n"));
    }

    [TestMethod]
    public void WhenFormatTemplateComesFromRuntime_ThenCorrectOutput()
    {
        var template = "Hello {0}, you have {1} new messages";

        var greeting = string.Format(template, "Ana", 4);

        Assert.AreEqual("Hello Ana, you have 4 new messages", greeting);
    }
}
