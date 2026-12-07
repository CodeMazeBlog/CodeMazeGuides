using CompareByteArraysInCsharp;

namespace CompareByteArraysInCsharpTests;

[TestClass]
public class CompareByteArraysUnitTests
{
    private readonly CompareByteArrays _compareByteArrays;
    private readonly byte[] _firstArray;
    private readonly byte[] _secondArray;
    private readonly byte[] _thirdArray;

    public CompareByteArraysUnitTests()
    {
        _compareByteArrays = new CompareByteArrays();
        _firstArray = new byte[] { 0, 1, 2, 3, 4 };
        _secondArray = new byte[] { 0, 1, 2, 3, 4 };
        _thirdArray = new byte[] { 0, 1, 2, 3, 5 };
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingSequenceEqual_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingSequenceEqual(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingSequenceEqual(_firstArray, _thirdArray));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingForLoop_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingForLoop(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingForLoop(_firstArray, _thirdArray));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingBinaryEquality_VerifyAccurateResults()
    {
        var (first, second, third) = _compareByteArrays.GenerateTestArrays();

        Assert.IsTrue(_compareByteArrays.CompareUsingBinaryEquality(first, (byte[])first.Clone()));
        Assert.IsFalse(_compareByteArrays.CompareUsingBinaryEquality(first, second));
        Assert.IsFalse(_compareByteArrays.CompareUsingBinaryEquality(first, third));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingExcept_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingExcept(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingExcept(_firstArray, _thirdArray));
    }

    [TestMethod]
    public void GivenSameBytesInADifferentOrder_WhenComparedUsingExcept_ReturnsTrueAnyway()
    {
        byte[] first = { 1, 2, 2 };
        byte[] second = { 2, 1, 1 };

        Assert.IsTrue(_compareByteArrays.CompareUsingExcept(first, second));
        Assert.IsFalse(_compareByteArrays.CompareUsingSequenceEqual(first, second));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingIStructuralEquatable_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingIStructuralEquatable(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingIStructuralEquatable(_firstArray, _thirdArray));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingPInvoke_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingPInvoke(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingPInvoke(_firstArray, _thirdArray));
    }

    [TestMethod]
    public void GivenByteArrays_WhenComparedUsingFixedTimeEquals_VerifyAccurateResults()
    {
        Assert.IsTrue(_compareByteArrays.CompareUsingFixedTimeEquals(_firstArray, _secondArray));
        Assert.IsFalse(_compareByteArrays.CompareUsingFixedTimeEquals(_firstArray, _thirdArray));
    }
}