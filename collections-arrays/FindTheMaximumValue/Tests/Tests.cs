using FindTheMaximumValue;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Tests;

[TestClass]
public class Tests
{
    private static readonly int[] sourceArray = new int[] { 3, 7, 23, 40, 37, 9, 19 };
    private static readonly Score[] scores =
    [
        new Score("Ana", 120),
        new Score("Marko", 310),
        new Score("Ivana", 275)
    ];
    private readonly ElementFinder _elementFinder = new();

    [TestMethod]
    public void GivenTheClassProgram_ThenRunTheMainMethodAndWriteResultsAtTheConsole()
    {
        Program.Main(Array.Empty<string>());

        Assert.AreEqual(1, Program.OutputResult);
    }

    [TestMethod]
    public void GivenAnSourceArray_ThenReturnTheMaximumElementUsingTheMethodGetLargestElementUsingMax()
    {
        var largestElement = _elementFinder.GetLargestElementUsingMax(sourceArray);

        Assert.AreEqual(40, largestElement);
    }

    [TestMethod]
    public void GivenAnSourceArray_ThenReturnTheMaximumElementUsingTheMethodGetLargestElementUsingOrderByDescending()
    {
        var largestElement = _elementFinder.GetLargestElementUsingOrderByDescending(sourceArray);

        Assert.AreEqual(40, largestElement);
    }

    [TestMethod]
    public void GivenAnSourceArray_ThenReturnTheMaximumElementUsingTheMethodGetLargestElementUsingMaxBy()
    {
        var largestElement = _elementFinder.GetLargestElementUsingMaxBy(sourceArray);

        Assert.AreEqual(40, largestElement);
    }

    [TestMethod]
    public void GivenAnSourceArray_ThenReturnTheMinimumElementUsingTheMethodGetSmallestElementUsingMinBy()
    {
        var smallestElement = _elementFinder.GetSmallestElementUsingMinBy(sourceArray);

        Assert.AreEqual(3, smallestElement);
    }

    [TestMethod]
    public void GivenAnSourceArray_ThenReturnTheMaximumElementUsingTheMethodGetLargestElementUsingFor()
    {
        var largestElement = _elementFinder.GetLargestElementUsingFor(sourceArray);

        Assert.AreEqual(40, largestElement);
    }

    [TestMethod]
    public void GivenAnArrayOfScores_ThenEveryApproachReturnsTheHighestScore()
    {
        Assert.AreEqual("Marko", _elementFinder.GetLargestElementUsingMax(scores).Player);
        Assert.AreEqual("Marko", _elementFinder.GetLargestElementUsingOrderByDescending(scores).Player);
        Assert.AreEqual("Marko", _elementFinder.GetLargestElementUsingMaxBy(scores).Player);
        Assert.AreEqual("Marko", _elementFinder.GetLargestElementUsingFor(scores).Player);
    }

    [TestMethod]
    public void GivenAnEmptyArray_ThenMaxThrowsInvalidOperationException()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => _elementFinder.GetLargestElementUsingMax(Array.Empty<int>()));
    }

    [TestMethod]
    public void GivenAnEmptyArray_ThenTheForLoopThrowsIndexOutOfRangeException()
    {
        Assert.ThrowsExactly<IndexOutOfRangeException>(() => _elementFinder.GetLargestElementUsingFor(Array.Empty<int>()));
    }

    [TestMethod]
    public void GivenAnEmptyArray_ThenGetLargestElementOrNullReturnsNull()
    {
        Assert.IsNull(_elementFinder.GetLargestElementOrNull(Array.Empty<int>()));
        Assert.AreEqual(40, _elementFinder.GetLargestElementOrNull(sourceArray));
    }
}
