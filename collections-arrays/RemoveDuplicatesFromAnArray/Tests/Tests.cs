using RemoveDuplicatesFromAnArray;
using Xunit;

namespace Tests;

public class Tests
{
    private readonly RemoveDuplicateElements _duplicatesRemoval = new();
    private readonly string[] _arrayWithDuplicateValues = ["value1", "value1", "value2", "value2"];
    private readonly string[] _unsortedArray = ["Lovely", "Boy", "Lovely", "Sunny", "Day"];

    [Fact]
    public void GivenAnArray_WhenCallingDistinctLINQMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.WithDistinctLINQMethod(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenMixedCaseValues_WhenCallingDistinctIgnoringCase_ThenKeepTheFirstSpelling()
    {
        var response = _duplicatesRemoval.WithDistinctIgnoringCase(["Lovely", "lovely", "Boy"]);
        Assert.Equal(["Lovely", "Boy"], response);
    }

    [Fact]
    public void GivenAnArray_WhenCallingGroupByAndSelectLINQMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.WithGroupByAndSelectLINQMethod(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenAnArray_WhenFindingRepeatedValues_ThenReturnOnlyTheRepeatedOnes()
    {
        var response = _duplicatesRemoval.FindRepeatedValues(_unsortedArray);
        Assert.Equal(["Lovely"], response);
    }

    [Fact]
    public void GivenAnArray_WhenCallingHashingMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.ByHashing(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenAnArray_WhenUsingConversionToHashSetMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.ByConvertingToHashSet(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenAnArray_WhenShiftingElements_ThenReturnUniqueValuesInTheirOriginalOrder()
    {
        var response = _duplicatesRemoval.IterationAndShiftingElements(_unsortedArray);
        Assert.Equal(["Lovely", "Boy", "Sunny", "Day"], response);
    }

    [Fact]
    public void GivenAnArray_WhenShiftingElements_ThenTheInputArrayChanges()
    {
        _duplicatesRemoval.IterationAndShiftingElements(_unsortedArray);
        Assert.Equal(["Lovely", "Boy", "Sunny", "Day", "Day"], _unsortedArray);
    }

    [Fact]
    public void GivenAnArray_WhenSwappingElements_ThenTheLastElementTakesThePlaceOfTheDuplicate()
    {
        var response = _duplicatesRemoval.IterationAndSwappingElements(_unsortedArray);
        Assert.Equal(["Lovely", "Boy", "Day", "Sunny"], response);
    }

    [Fact]
    public void GivenAnArray_WhenCallingIterationWithDictionaryMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.IterationWithDictionary(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenAnArray_WhenCallingIterationWithDictionaryOptMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.IterationWithDictionaryOpt(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }

    [Fact]
    public void GivenAnArray_WhenUsingRecursiveMethod_ThenReturnUniqueValues()
    {
        var response = _duplicatesRemoval.RecursiveMethod(_arrayWithDuplicateValues);
        Assert.Equal(["value1", "value2"], response);
    }
}
