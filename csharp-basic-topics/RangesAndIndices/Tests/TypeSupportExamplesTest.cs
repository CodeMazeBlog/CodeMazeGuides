using RangesAndIndicesExample;

namespace Tests;

public class TypeSupportExamplesTest
{
    [Fact]
    public void GivenList_WhenGetThreeElementsFromMiddleIsInvoked_ThenReturnsThreeElementsFromMiddle()
    {
        var names = new List<string> { "A", "B", "C", "D", "E", "F", "G" };

        var result = TypeSupportExamples.GetThreeElementsFromMiddle(names);

        Assert.Equal(["D", "E", "F"], result);
    }

    [Fact]
    public void GivenStringArray_WhenArrayRangeIsChanged_ThenSourceStaysTheSame()
    {
        string[] names = ["A", "B", "C", "D", "E", "F", "G"];

        var result = TypeSupportExamples.ChangeArrayRange(names);

        Assert.Equal("D", result[3]);
    }

    [Fact]
    public void GivenStringArray_WhenSpanRangeIsChanged_ThenSourceChanges()
    {
        string[] names = ["A", "B", "C", "D", "E", "F", "G"];

        var result = TypeSupportExamples.ChangeSpanRange(names);

        Assert.Equal("Changed", result[3]);
    }
}
