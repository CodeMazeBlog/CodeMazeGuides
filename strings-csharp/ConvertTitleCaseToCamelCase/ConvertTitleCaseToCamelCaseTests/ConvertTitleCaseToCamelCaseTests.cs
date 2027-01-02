using ConvertTitleCaseToCamelCase;
using System.Globalization;
using System.Text.Json;
using Xunit;

namespace ConvertTitleCaseToCamelCaseTests;

public class ConvertTitleCaseToCamelCaseUnitTest
{
    [Theory]
    [InlineData("Welcome to the Maze", "welcomeToTheMaze")]
    [InlineData("Welcome To The Maze", "welcomeToTheMaze")]
    [InlineData("WelcomeToTheMaze", "welcomeToTheMaze")]
    [InlineData("Welcome_To_The_Maze", "welcomeToTheMaze")]
    [InlineData("ISODate", "isoDate")]
    [InlineData("IOStream", "ioStream")]
    [InlineData("A Big Maze", "aBigMaze")]
    [InlineData("HTML5Parser", "html5Parser")]
    [InlineData("helloWorld", "helloWorld")]
    [InlineData("Élan Vital", "élanVital")]
    [InlineData("WELCOME TO THE MAZE", "welcomeTOTHEMAZE")]
    [InlineData("Parse ISO Date", "parseISODate")]
    [InlineData("Don't Panic", "don'tPanic")]
    [InlineData("Well-Known Fact", "well-KnownFact")]
    [InlineData("x_y_axis", "xYAxis")]
    public void GivenTitleCaseString_WhenConvertedByToCamelCase_ThenVerifyOutputAsCamelCaseString(string inputString, string expectedOutput)
    {
        var camelCaseString = inputString.ToCamelCase();

        Assert.Equal(expectedOutput, camelCaseString);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("_")]
    public void GivenStringWithoutWords_WhenConvertedByToCamelCase_ThenReturnsEmptyString(string inputString)
    {
        Assert.Equal(string.Empty, inputString.ToCamelCase());
        Assert.Equal(string.Empty, inputString.ToCamelCaseWithPolicies());
    }

    [Fact]
    public void GivenTurkishCulture_WhenConvertedByToCamelCase_ThenResultDoesNotChange()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");

            Assert.Equal("isoDate", "ISODate".ToCamelCase());
            Assert.Equal("welcomeIntoIstanbul", "Welcome into Istanbul".ToCamelCase());
            Assert.Equal("isoDate", "ISODate".ToCamelCaseWithPolicies());
            Assert.Equal("welcomeIntoIstanbul", "Welcome into Istanbul".ToCamelCaseWithPolicies());
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("Welcome To The Maze", "welcomeToTheMaze")]
    [InlineData("Welcome_To_The_Maze", "welcomeToTheMaze")]
    [InlineData("ISODate", "isoDate")]
    [InlineData("HTML5Parser", "html5Parser")]
    [InlineData("WELCOME TO THE MAZE", "welcomeToTheMaze")]
    [InlineData("Parse ISO Date", "parseIsoDate")]
    [InlineData("Don't Panic", "don'TPanic")]
    [InlineData("Well-Known Fact", "well-KnownFact")]
    [InlineData("x_y_axis", "xyAxis")]
    [InlineData("helloWorld", "helloWorld")]
    [InlineData("A Big Maze", "aBigMaze")]
    [InlineData("Élan Vital", "élanVital")]
    public void GivenTitleCaseString_WhenConvertedWithPolicies_ThenVerifyOutputAsCamelCaseString(string inputString, string expectedOutput)
    {
        Assert.Equal(expectedOutput, inputString.ToCamelCaseWithPolicies());
    }

    [Theory]
    [InlineData("Welcome To The Maze", "welcome To The Maze")]
    [InlineData("Welcome_To_The_Maze", "welcome_To_The_Maze")]
    [InlineData("ISODate", "isoDate")]
    [InlineData("HTML5Parser", "htmL5Parser")]
    [InlineData("WELCOME TO THE MAZE", "welcome TO THE MAZE")]
    [InlineData("Parse ISO Date", "parse ISO Date")]
    [InlineData("Don't Panic", "don't Panic")]
    [InlineData("Well-Known Fact", "well-Known Fact")]
    [InlineData("x_y_axis", "x_y_axis")]
    public void GivenString_WhenOnlyCamelCasePolicyIsUsed_ThenSeparatorsStay(string inputString, string expectedOutput)
    {
        Assert.Equal(expectedOutput, JsonNamingPolicy.CamelCase.ConvertName(inputString));
    }
}
