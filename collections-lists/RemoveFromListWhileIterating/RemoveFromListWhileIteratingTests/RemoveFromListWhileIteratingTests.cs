using RemoveFromListWhileIterating;

namespace RemoveFromListWhileIteratingTests;

[TestClass]
public class RemoveFromListWhileIteratingTests
{
    private static List<int> CreateNumberList() => Enumerable.Range(1, 20).ToList();

    private static readonly List<int> _oddNumbers = CreateNumberList().Where(i => i % 2 != 0).ToList();

    [TestMethod]
    public void WhenIteratingForward_ThenExceptionIsThrown()
    {
        var numberList = CreateNumberList();

        var exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => RemoveFromListWhileIteratingProgram.NaiveIterateRemove(numberList));

        Assert.StartsWith("Collection was modified", exception.Message);
    }

    [TestMethod]
    public void WhenIteratingBackwards_RemoveSucceedsAndOriginalIsModified()
    {
        var numberList = CreateNumberList();

        var filteredList = RemoveFromListWhileIteratingProgram.ReverseIterate(numberList);

        CollectionAssert.AreEqual(_oddNumbers, filteredList);
        Assert.AreSame(numberList, filteredList);
    }

    [TestMethod]
    public void WhenUsingToList_NoExceptionIsThrownAndOriginalIsModified()
    {
        var numberList = CreateNumberList();

        var filteredList = RemoveFromListWhileIteratingProgram.SimpleIterateRemoveWithToList(numberList);

        CollectionAssert.AreEqual(_oddNumbers, filteredList);
        Assert.AreSame(numberList, filteredList);
    }

    [TestMethod]
    public void WhenUsingRemoveAll_ListIsFilteredAndOriginalIsModified()
    {
        var numberList = CreateNumberList();

        var filteredList = RemoveFromListWhileIteratingProgram.OneLineRemoveAll(numberList);

        CollectionAssert.AreEqual(_oddNumbers, filteredList);
        Assert.AreSame(numberList, filteredList);
    }

    [TestMethod]
    public void WhenUsingRemoveAllWithSideEffect_ListIsFilteredAndOriginalIsModified()
    {
        var numberList = CreateNumberList();

        var filteredList = RemoveFromListWhileIteratingProgram.OneLineRemoveAllWithSideEffect(numberList);

        CollectionAssert.AreEqual(_oddNumbers, filteredList);
        Assert.AreSame(numberList, filteredList);
    }

    [TestMethod]
    public void WhenUsingWhereAndToList_NewListIsFilteredAndOriginalIsUnchanged()
    {
        var numberList = CreateNumberList();

        var filteredList = RemoveFromListWhileIteratingProgram.FilterToNewList(numberList);

        CollectionAssert.AreEqual(_oddNumbers, filteredList);
        Assert.AreNotSame(numberList, filteredList);
        Assert.HasCount(20, numberList);
    }
}
