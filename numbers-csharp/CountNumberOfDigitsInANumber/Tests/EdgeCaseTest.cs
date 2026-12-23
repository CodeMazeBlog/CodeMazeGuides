namespace Tests;

[TestClass]
public class EdgeCaseTest
{
    [TestMethod]
    [DataRow(9, 1)]
    [DataRow(10, 2)]
    [DataRow(99, 2)]
    [DataRow(100, 3)]
    [DataRow(999_999_999, 9)]
    [DataRow(1_000_000_000, 10)]
    [DataRow(-9, 1)]
    [DataRow(-10, 2)]
    [DataRow(int.MaxValue, 10)]
    [DataRow(int.MinValue, 10)]
    public void WhenNumberIsAtABoundary_ThenEveryMethodReturnsTheRightNumberOfDigits(int number, int expected)
    {
        Assert.AreEqual(expected, DigitCounter.GetIterativeCount(number));
        Assert.AreEqual(expected, DigitCounter.GetRecursiveCount(number));
        Assert.AreEqual(expected, DigitCounter.GetLog10Count(number));
        Assert.AreEqual(expected, DigitCounter.GetStringLengthCount(number));
        Assert.AreEqual(expected, DigitCounter.GetIfChainCount(number));
        Assert.AreEqual(expected, DigitCounter.GetBitManipulationCount(number));
        Assert.AreEqual(expected, DigitCounter.GetFastCount(number));
    }
}
