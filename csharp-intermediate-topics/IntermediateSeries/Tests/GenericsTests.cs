using GenericConstraints;

namespace Tests;

public class GenericsTests
{
    [Fact]
    public void WhenGenericClassRuns_ThenTheSameClassWorksWithNumbersAndNames()
    {
        var lines = ConsoleRunner.Run("GenericClass");

        Assert.Equal(
        [
            "5",
            "8",
            "12",
            "74",
            "13",
            "",
            "Element on the selected index is: 74",
            "Name on the selected index is: Jane"
        ], lines);
    }

    [Fact]
    public void WhenGenericConstraintsRuns_ThenTheClassReadsTheNameOfEachStudent()
    {
        var lines = ConsoleRunner.Run("GenericConstraints");

        Assert.Equal(["John", "Jane", "Element on the selected index is: Jane"], lines);
    }

    [Fact]
    public void WhenGenericMethodsRuns_ThenTheMethodWorksWithAndWithoutTheWrittenType()
    {
        var lines = ConsoleRunner.Run("GenericMethods");

        Assert.Equal(["5 and 8", "John and Jane", "12 and 74"], lines);
    }

    [Fact]
    public void WhenElementsAreAddedTwice_ThenTheSecondCallStartsAtIndexZeroAgain()
    {
        var initializer = new GenericClass.CollectionInitializer<int>(3);

        initializer.AddElementsToCollection(5, 8, 12);
        initializer.AddElementsToCollection(74);

        Assert.Equal([74, 8, 12], initializer.RetrieveAllElements());
    }

    [Fact]
    public void WhenThereAreMoreElementsThanPlaces_ThenIndexOutOfRangeExceptionIsThrown()
    {
        var initializer = new GenericClass.CollectionInitializer<int>(2);

        Assert.Throws<IndexOutOfRangeException>(() => initializer.AddElementsToCollection(5, 8, 12));
        Assert.Equal([5, 8], initializer.RetrieveAllElements());
    }

    [Fact]
    public void WhenTheIndexDoesNotExist_ThenIndexOutOfRangeExceptionIsThrown()
    {
        var initializer = new GenericClass.CollectionInitializer<int>(2);

        Assert.Throws<IndexOutOfRangeException>(() => initializer.RetrieveElementOnIndex(2));
    }

    [Fact]
    public void WhenNoElementIsAdded_ThenThePlacesHoldTheDefaultValueOfTheType()
    {
        var numbers = new GenericClass.CollectionInitializer<int>(1);
        var names = new GenericClass.CollectionInitializer<string>(1);

        Assert.Equal(0, numbers.RetrieveElementOnIndex(0));
        Assert.Null(names.RetrieveElementOnIndex(0));
    }

    [Fact]
    public void WhenAnObjectArrayHoldsAText_ThenTheCastToANumberFailsAtRunTime()
    {
        object[] collection = [5, "John"];

        Assert.Equal(5, (int)collection[0]);
        Assert.Throws<InvalidCastException>(() => (int)collection[1]);
    }

    [Fact]
    public void WhenTheConstraintIsStudent_ThenADerivedClassIsAcceptedToo()
    {
        var initializer = new CollectionInitializer<Graduate>(1);

        initializer.AddElementsToCollection(new Graduate("Jane", 24));

        Assert.Equal("Jane", initializer.RetrieveElementOnIndex(0).Name);
    }

    private class Graduate(string name, int age) : Student(name, age);
}
