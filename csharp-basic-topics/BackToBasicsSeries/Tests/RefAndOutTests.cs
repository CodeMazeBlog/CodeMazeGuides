namespace Tests;

public class RefAndOutTests
{
    [Fact]
    public void PassingByValueLeavesTheOriginalVariableUnchanged()
        => Assert.Equal(
            [
                "Value of the number prior to ChangeAndWrite call is: 5",
                "Inside ChangeAndWrite method, number value is: 10",
                "Value of the number after the ChangeAndWrite call is: 5"
            ],
            ConsoleRunner.Run("PassingByValue"));

    [Fact]
    public void RefAndOutChangeTheOriginalValueTypeVariable()
        => Assert.Equal(
            [
                "Before calling the ChangeRef method the numberRef is 15",
                "Inside the ChangeRef method the numberRef is 25",
                "After calling the ChangeRef method the numberRef is 25",
                "",
                "Before calling the ChangeOut method the numberOut is unassigned",
                "Inside the ChangeOut method the numberOut is 60",
                "After calling the ChangeOut method the numberOut is 60"
            ],
            ConsoleRunner.Run("RefAndOutValueTypes"));

    [Fact]
    public void ChangingThePropertyIsVisibleToTheCaller()
        => Assert.Equal(
            [
                "Before ChangeColor method: Blue",
                "Inside the ChangeColor method the color is Green",
                "After the ChangeColor method: Green"
            ],
            ConsoleRunner.Run("RefAndOutReferenceTypes")[..3]);

    [Fact]
    public void NewObjectWithoutRefIsNotVisibleToTheCaller()
        => Assert.Equal(
            [
                "Before CreateNewObjectWithoutRef method: Green",
                "Inside the CreateNewObjectWithoutRef method the color of new pen object is Red",
                "After CreateNewObjectWithoutRef method: Green"
            ],
            ConsoleRunner.Run("RefAndOutReferenceTypes")[4..7]);

    [Fact]
    public void NewObjectWithRefReplacesTheObjectOfTheCaller()
        => Assert.Equal(
            [
                "Before CreateNewObjectWithRef method: Green",
                "Inside the CreateNewObjectWithRef method the color of new pen object is Yellow",
                "After CreateNewObjectWithRef method: Yellow"
            ],
            ConsoleRunner.Run("RefAndOutReferenceTypes")[8..]);
}
