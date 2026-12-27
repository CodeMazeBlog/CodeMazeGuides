using System.Globalization;

namespace Tests;

public class MethodsTests
{
    [Fact]
    public void GetValueReturnsTheNumberPlusThreeAndTheArgumentTypeChoosesTheOverload()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var lines = ConsoleRunner.Run("MethodSignatures");

            Assert.Equal(["8", "John", "5.5"], lines);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void WriteAllNumbersIsCalledFromMainAndPrintsItsThreeArguments()
        => Assert.Equal(["15 16 67"], ConsoleRunner.Run("ParametersAndArguments"));

    [Fact]
    public void MethodsExamplePrintsSumSubtractionAndMultiplication()
    {
        var lines = ConsoleRunner.Run("MethodsExample", "12", "10");

        Assert.Equal(
            [
                "Enter the first number: ",
                "Enter the second number: ",
                "Sum result: 22",
                "Subtraction result: 2",
                "Multiplication result: 120"
            ],
            lines);
    }

    [Fact]
    public void OptionalParameterUsesTheDefaultValueUntilAnArgumentReplacesIt()
        => Assert.Equal(["30", "55"], ConsoleRunner.Run("OptionalParameters"));
}
