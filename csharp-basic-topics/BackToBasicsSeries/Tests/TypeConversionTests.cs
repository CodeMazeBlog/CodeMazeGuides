using System.Globalization;

namespace Tests;

public class TypeConversionTests
{
    [Theory]
    [InlineData("en-US", "22.45")]
    [InlineData("de-DE", "22,45")]
    public void IntIsConvertedToDoubleInAnExpression(string culture, string expected)
        => Assert.Equal([expected], RunWithCulture("ImplicitConversion", culture));

    [Fact]
    public void IntResultIsConvertedToDoubleWhenItIsStored()
        => Assert.Equal(["2"], ConsoleRunner.Run("StoringTheResult"));

    [Fact]
    public void DivisionOfTwoIntegersLosesTheFractionBeforeTheConversion()
        => Assert.Equal(["4"], ConsoleRunner.Run("IntegerDivision"));

    [Fact]
    public void CastToIntDropsTheFraction()
        => Assert.Equal(["10"], ConsoleRunner.Run("ExplicitConversion"));

    [Theory]
    [InlineData("en-US", "4.2")]
    [InlineData("de-DE", "4,2")]
    public void CastOfOneOperandKeepsTheFraction(string culture, string expected)
        => Assert.Equal([expected], RunWithCulture("CastInDivision", culture));

    [Fact]
    public void ConvertClassConvertsBetweenNumbersAndTextAndRounds()
        => Assert.Equal(["15", "15", "16", "10", "11"], ConsoleRunner.Run("ConvertClass"));

    [Fact]
    public void CastWorksOnEitherOperandButNotOnTheFinishedResult()
    {
        int x = 21;
        int y = 5;

        Assert.Equal(4.2, (double)x / y);
        Assert.Equal(4.2, x / (double)y);
        Assert.Equal(4.0, (double)(x / y));
    }

    [Theory]
    [InlineData(2.5, 2)]
    [InlineData(3.5, 4)]
    [InlineData(10.5, 10)]
    [InlineData(-10.7, -11)]
    public void ConvertRoundsAHalfToTheEvenNumber(double value, int expected)
        => Assert.Equal(expected, Convert.ToInt32(value));

    [Fact]
    public void CastOfANegativeNumberDropsTheFraction()
    {
        double value = -10.7;

        Assert.Equal(-10, (int)value);
    }

    [Fact]
    public void ValueThatDoesNotFitChangesSilentlyWithACast()
    {
        int value = 300;

        Assert.Equal(44, (byte)value);
        Assert.Throws<OverflowException>(() => checked((byte)value));
        Assert.Throws<OverflowException>(() => Convert.ToByte(value));
    }

    [Fact]
    public void ImplicitConversionFromIntToFloatCanLoseDigits()
    {
        int value = 16_777_217;
        float converted = value;

        Assert.Equal(16_777_216, (int)converted);
    }

    [Fact]
    public void TextThatIsNotANumberFails()
        => Assert.Throws<FormatException>(() => Convert.ToInt32("fifteen"));

    [Fact]
    public void ConvertThrowsWhenTheNumberDoesNotFitInAnInt()
        => Assert.Throws<OverflowException>(() => Convert.ToInt32(3_000_000_000.0));

    private static string[] RunWithCulture(string project, string culture)
    {
        var original = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            return ConsoleRunner.Run(project);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
