using CsharpLists;

namespace TestLists;

[TestClass]
public class ListTests
{
    [TestMethod]
    public void GivenEmptyList_AddItems()
    {
        var operations = new ListOperations();
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa"];

        var countries = operations.AddElements();

        Assert.AreEqual(countries.Count, otherCountries.Count);
    }

    [TestMethod]
    public void GivenArray_AddItemsToList()
    {
        var operations = new ListOperations();
        string[] otherCountries = ["Russia", "Bulgaria", "South Africa"];

        var countries = operations.AddElements();
        countries.AddRange(otherCountries);

        Assert.AreEqual(6, countries.Count);
    }

    [TestMethod]
    public void GivenNonEmptyList_InsertListItem()
    {
        var operations = new ListOperations();
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa"];
        var countries = operations.AddElements();

        countries.Insert(1, "Canada");
        countries.InsertRange(countries.Count - 1, otherCountries);

        Assert.AreEqual("Canada", countries[1]);
        Assert.AreEqual("Italy", countries[^1]);
        Assert.AreEqual(7, countries.Count);
    }

    [TestMethod]
    public void GivenList_ReadListItem()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa"];

        var result = from s in otherCountries
                     where s.Equals("South Africa")
                     select s;

        var found = string.Empty;

        foreach (var item in otherCountries)
        {
            if (item.Equals("South Africa"))
                found = item;
        }

        Assert.AreEqual("South Africa", otherCountries[2]);
        Assert.AreEqual("South Africa", found);
        Assert.AreEqual("South Africa", result.First());
    }

    [TestMethod]
    public void GivenNonEmptyList_RemoveListItem()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa", "Mexico", "USA"];

        otherCountries.Remove("Russia");

        Assert.AreEqual(4, otherCountries.Count);
        CollectionAssert.DoesNotContain(otherCountries, "Russia");
    }

    [TestMethod]
    public void GivenNonEmptyList_RemoveAtItemPosition()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa", "Mexico", "USA"];

        otherCountries.RemoveAt(0);

        Assert.AreEqual(4, otherCountries.Count);
        CollectionAssert.DoesNotContain(otherCountries, "Russia");
    }

    [TestMethod]
    public void GivenNonEmptyList_RemoveRangeListItems()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa", "Mexico", "USA"];

        otherCountries.RemoveRange(0, 2);

        Assert.AreEqual(3, otherCountries.Count);
        CollectionAssert.DoesNotContain(otherCountries, "Russia");
        CollectionAssert.DoesNotContain(otherCountries, "Bulgaria");
    }

    [TestMethod]
    public void GivenNonEmptyList_ClearList()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa", "Mexico", "USA"];

        otherCountries.Clear();

        Assert.AreEqual(0, otherCountries.Count);
    }

    [TestMethod]
    public void GivenNonEmptyList_CheckContainsListItem()
    {
        List<string> otherCountries = ["Russia", "Bulgaria", "South Africa"];

        Assert.IsTrue(otherCountries.Contains("Russia"));
        Assert.IsTrue(otherCountries.Contains("South Africa"));
        Assert.IsFalse(otherCountries.Contains("Malawi"));
        Assert.IsFalse(otherCountries.Contains("russia"));
    }
}
