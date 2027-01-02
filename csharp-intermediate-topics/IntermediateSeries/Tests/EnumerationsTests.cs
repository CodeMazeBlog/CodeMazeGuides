namespace Tests;

public class EnumerationsTests
{
    [Fact]
    public void WhenDaysInWeekExampleRuns_ThenItPrintsTheNameTheTypeOfDayAndTheNumber()
    {
        var lines = ConsoleRunner.Run("DaysInWeekExample");

        Assert.Equal(["Monday", "Monday is a working day", "Sunday is a weekend day", "0"], lines);
    }

    [Fact]
    public void WhenEnumerationValuesRuns_ThenANumberWithoutANameStaysANumber()
    {
        var lines = ConsoleRunner.Run("EnumerationValues");

        Assert.Equal(["1", "7", "Wednesday", "8"], lines);
    }

    [Fact]
    public void WhenAssignedValuesRuns_ThenItPrintsTheAssignedNumbers()
    {
        var lines = ConsoleRunner.Run("AssignedValues");

        Assert.Equal(["35", "12"], lines);
    }

    [Fact]
    public void WhenUnderlyingTypeRuns_ThenShortTakesTwoBytesAndIntFour()
    {
        var lines = ConsoleRunner.Run("UnderlyingType");

        Assert.Equal(["6", "2", "4"], lines);
    }

    [Fact]
    public void WhenWeDoNotAssignValues_ThenTheyGoFromZeroToSixInTheOrderOfTheNames()
    {
        int[] numbers = Enum.GetValues<DaysInWeekExample.DaysInWeek>().Select(day => (int)day).ToArray();

        Assert.Equal([0, 1, 2, 3, 4, 5, 6], numbers);
        Assert.Equal("Sunday", ((DaysInWeekExample.DaysInWeek)6).ToString());
    }

    [Fact]
    public void WhenMondayIsOne_ThenTheOtherDaysGoUpToSevenAndTheDefaultValueHasNoName()
    {
        int[] numbers = Enum.GetValues<EnumerationValues.DaysInWeek>().Select(day => (int)day).ToArray();

        Assert.Equal([1, 2, 3, 4, 5, 6, 7], numbers);
        Assert.Equal("0", default(EnumerationValues.DaysInWeek).ToString());
        Assert.False(Enum.IsDefined(default(EnumerationValues.DaysInWeek)));
    }

    [Fact]
    public void WhenWeDeclareAnEnumeration_ThenItIsAValueTypeOverIntOrTheTypeWeChoose()
    {
        Assert.True(typeof(DaysInWeekExample.DaysInWeek).IsValueType);
        Assert.Equal(typeof(int), Enum.GetUnderlyingType(typeof(DaysInWeekExample.DaysInWeek)));
        Assert.Equal(typeof(short), Enum.GetUnderlyingType(typeof(UnderlyingType.DaysInWeek)));
    }

    [Fact]
    public void WhenOnlyOneElementHasAValue_ThenTheNextOneIsGreaterByOne()
    {
        Assert.Equal(0, (int)Mixed.First);
        Assert.Equal(20, (int)Mixed.Second);
        Assert.Equal(21, (int)Mixed.Third);
    }

    [Fact]
    public void WhenTwoNamesHaveTheSameValue_ThenTheyAreEqual()
    {
        Assert.True(SameValue.First == SameValue.AlsoFirst);
    }

    [Fact]
    public void WhenWeUseDayOfWeekFromDotNet_ThenSundayIsZeroAndSaturdayIsSix()
    {
        Assert.Equal(0, (int)DayOfWeek.Sunday);
        Assert.Equal(1, (int)DayOfWeek.Monday);
        Assert.Equal(6, (int)DayOfWeek.Saturday);
    }

    private enum Mixed
    {
        First,
        Second = 20,
        Third
    }

    private enum SameValue
    {
        First = 1,
        AlsoFirst = 1
    }
}
