using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace CheckStringEndsWithNumberTests;

[TestClass]
public class CheckStringEndsWithNumberTests
{
    [TestMethod]
    [DataRow("Hello", false)]
    [DataRow("Hello1", true)]
    [DataRow("1Hello", false)]
    [DataRow("Total: 3.5", true)]
    [DataRow("Hello\u0663", true)]
    [DataRow("Hello1\n", false)]
    public void GivenString_WhenUsingIsDigitWithLast_ThenReturnExpected(string inputString, bool expected)
    {
        bool result = char.IsDigit(inputString.Last());

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("Hello", false)]
    [DataRow("Hello1", true)]
    [DataRow("1Hello", false)]
    [DataRow("Total: 3.5", true)]
    [DataRow("Hello\u0663", true)]
    [DataRow("Hello1\n", false)]
    public void GivenString_WhenUsingIsDigitWithIndexFromEnd_ThenReturnExpected(string inputString, bool expected)
    {
        bool result = char.IsDigit(inputString[^1]);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("Hello", false)]
    [DataRow("Hello1", true)]
    [DataRow("1Hello", false)]
    [DataRow("Total: 3.5", true)]
    [DataRow("Hello\u0663", false)]
    [DataRow("Hello1\n", false)]
    public void GivenString_WhenUsingCharacterComparison_ThenReturnExpected(string inputString, bool expected)
    {
        var lastChar = inputString.Last();

        bool result = lastChar >= '0' && lastChar <= '9';

        Assert.AreEqual(expected, result);
        Assert.AreEqual(char.IsAsciiDigit(lastChar), result);
    }

    [TestMethod]
    [DataRow("Hello", false)]
    [DataRow("Hello1", true)]
    [DataRow("1Hello", false)]
    [DataRow("Total: 3.5", true)]
    [DataRow("Hello\u0663", true)]
    [DataRow("Hello1\n", false)]
    public void GivenString_WhenUsingSubstring_ThenReturnExpected(string inputString, bool expected)
    {
        bool result = inputString.Substring(inputString.Length - 1).All(char.IsDigit);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("Hello", false)]
    [DataRow("Hello1", true)]
    [DataRow("1Hello", false)]
    [DataRow("Total: 3.5", true)]
    [DataRow("Hello\u0663", true)]
    [DataRow("Hello1\n", true)]
    [DataRow("", false)]
    public void GivenString_WhenUsingRegex_ThenReturnExpected(string inputString, bool expected)
    {
        var regex = new Regex(@"\d+$");

        bool result = regex.IsMatch(inputString);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GivenEmptyString_WhenReadingLastCharacter_ThenThrow()
    {
        string inputString = "";

        Assert.ThrowsExactly<InvalidOperationException>(() => char.IsDigit(inputString.Last()));
        Assert.ThrowsExactly<IndexOutOfRangeException>(() => char.IsDigit(inputString[^1]));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => inputString.Substring(inputString.Length - 1).All(char.IsDigit));
    }

    [TestMethod]
    public void GivenNullString_WhenUsingAnyMethod_ThenThrow()
    {
        string inputString = null!;
        var regex = new Regex(@"\d+$");

        Assert.ThrowsExactly<ArgumentNullException>(() => char.IsDigit(inputString.Last()));
        Assert.ThrowsExactly<NullReferenceException>(() => char.IsDigit(inputString[^1]));
        Assert.ThrowsExactly<NullReferenceException>(
            () => inputString.Substring(inputString.Length - 1).All(char.IsDigit));
        Assert.ThrowsExactly<ArgumentNullException>(() => regex.IsMatch(inputString));
    }

    [TestMethod]
    [DataRow("Hello123", "123")]
    [DataRow("Hello007", "007")]
    [DataRow("Hello", "")]
    [DataRow("Hello1\n", "")]
    public void GivenString_WhenMatchingTrailingDigits_ThenReturnThem(string inputString, string expected)
    {
        Match match = Regex.Match(inputString, @"[0-9]+\z");

        Assert.AreEqual(expected, match.Value);
    }

    [TestMethod]
    [DataRow("Hello1", true)]
    [DataRow("Hello", false)]
    [DataRow("Hello\u0663", false)]
    [DataRow("Hello1\n", false)]
    [DataRow("", false)]
    [DataRow(null, false)]
    public void GivenAnyString_WhenUsingEndsWithDigit_ThenNeverThrow(string? inputString, bool expected)
    {
        Assert.AreEqual(expected, EndsWithDigit(inputString));
    }

    [TestMethod]
    [DataRow("Hello12", true)]
    [DataRow("Hello112", true)]
    [DataRow("Hello13", false)]
    [DataRow("", false)]
    public void GivenString_WhenUsingEndsWith_ThenCompareTheText(string inputString, bool expected)
    {
        Assert.AreEqual(expected, inputString.EndsWith("12", StringComparison.Ordinal));
        Assert.AreEqual(expected, inputString.EndsWith('2'));
    }

    static bool EndsWithDigit(string? input) =>
        !string.IsNullOrEmpty(input) && char.IsAsciiDigit(input[^1]);
}
