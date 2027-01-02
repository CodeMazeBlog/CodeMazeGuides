using CsharpLists;

namespace TestLists;

[TestClass]
public class ListBehaviorTests
{
    [TestMethod]
    public void GivenEqualValues_WhenContainsIsCalled_ThenOnlyRecordsMatch()
    {
        List<Country> countryObjects = [new Country("Italy")];
        List<CountryRecord> countryRecords = [new CountryRecord("Italy")];

        var foundObject = countryObjects.Contains(new Country("Italy"));
        var foundRecord = countryRecords.Contains(new CountryRecord("Italy"));

        Assert.IsFalse(foundObject);
        Assert.IsTrue(foundRecord);
    }

    [TestMethod]
    public void GivenListWithInitialCapacity_WhenCreated_ThenItHoldsNoItems()
    {
        var countries = new List<string>(200);

        Assert.AreEqual(0, countries.Count);
        Assert.IsGreaterThanOrEqualTo(200, countries.Capacity);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => countries[0]);
    }

    [TestMethod]
    public void GivenReadOnlyWrapper_WhenListChanges_ThenWrapperShowsTheChange()
    {
        List<string> countries = ["Italy"];
        var readOnlyCountries = countries.AsReadOnly();

        countries.Add("Mexico");

        Assert.AreEqual(2, readOnlyCountries.Count);
    }
}
