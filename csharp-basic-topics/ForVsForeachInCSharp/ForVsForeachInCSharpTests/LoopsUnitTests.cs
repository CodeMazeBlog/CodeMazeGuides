using ForVsForeachInCSharp;

namespace ForVsForeachInCSharpTests;

[TestClass]
public class LoopsUnitTests
{
    [TestMethod]
    public void GivenAListWithSpareCapacity_WhenSummed_ThenBothLoopsReturnTheSameSum()
    {
        var list = new List<int>(capacity: 8) { 1, 2, 3 };

        Assert.AreEqual(6L, Loops.SumWithFor(list));
        Assert.AreEqual(6L, Loops.SumWithForEach(list));
    }

    [TestMethod]
    public void GivenAList_WhenItemIsRemovedInsideForeach_ThenThrows()
    {
        List<int> numbers = [1, 2, 4, 5, 6];

        Assert.ThrowsExactly<InvalidOperationException>(() =>
        {
            foreach (var number in numbers)
            {
                if (number % 2 == 0)
                {
                    numbers.Remove(number);
                }
            }
        });
    }
}
