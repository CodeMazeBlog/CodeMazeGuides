using Lucene.NetBasicExample;

namespace Lucene.NetBasicExampleTests;

[TestClass]
[DoNotParallelize]
public class LuceneDotNetBasicExamplesTest
{
    private SearchEngine _searchEngine = null!;

    [TestInitialize]
    public void Setup()
    {
        _searchEngine = new SearchEngine();
        _searchEngine.Index();
    }

    [TestCleanup]
    public void Cleanup() => _searchEngine.Dispose();

    [TestMethod]
    public void WhenCallingGetData_ThenTenPeopleAreReturned()
    {
        Assert.HasCount(10, SearchEngine.GetData());
    }

    [TestMethod]
    public void WhenSearchingFirstName_ThenOnlyWholeWordMatches()
    {
        var result = _searchEngine.Search("fred");

        Assert.HasCount(1, result);
        Assert.Contains("Fred George Herb A tall thin man.", result[0]);
    }

    [TestMethod]
    public void WhenSearchingTwoWords_ThenDocumentsWithBothComeFirst()
    {
        var result = _searchEngine.Search("tall thin");

        Assert.HasCount(4, result);
        Assert.Contains("A tall thin man.", result[0]);
        Assert.Contains("A tall thin woman.", result[1]);
    }

    [TestMethod]
    public void WhenCallingAddToIndex_ThenNewEntryIsFound()
    {
        _searchEngine.AddToIndex();

        Assert.HasCount(1, _searchEngine.Search("AddedFirstName"));
    }

    [TestMethod]
    public void WhenCallingChangeInIndex_ThenOnlyUpdatedEntryIsFound()
    {
        _searchEngine.AddToIndex();
        _searchEngine.ChangeInIndex();

        Assert.HasCount(1, _searchEngine.Search("UpdatedFirstName"));
        Assert.IsEmpty(_searchEngine.Search("AddedFirstName"));
    }

    [TestMethod]
    public void WhenCallingDeleteFromIndex_ThenEntryIsNotFound()
    {
        _searchEngine.AddToIndex();
        _searchEngine.ChangeInIndex();
        _searchEngine.DeleteFromIndex();

        Assert.IsEmpty(_searchEngine.Search("UpdatedFirstName"));
    }

    [TestMethod]
    [DataRow("tall (thin", 4)]
    [DataRow("tall AND", 4)]
    [DataRow("*tall", 4)]
    [DataRow("(", 0)]
    [DataRow("/(tall/", 4)]
    public void WhenInputHasBrokenQuerySyntax_ThenItIsSearchedAsPlainText(string input, int expectedCount)
    {
        Assert.HasCount(expectedCount, _searchEngine.Search(input));
    }

    [TestMethod]
    public void WhenInputUsesOperators_ThenTheyStillWork()
    {
        Assert.HasCount(2, _searchEngine.Search("tall AND thin"));
        Assert.HasCount(2, _searchEngine.Search("Description:thin"));
    }
}
