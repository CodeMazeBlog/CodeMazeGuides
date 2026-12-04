namespace ListExistsInAnotherCSharpTests;

[TestClass]
public class ListExistsInAnotherUnitTests
{
    private readonly List<int> _firstList;
    private readonly List<int> _secondList;
    private readonly List<int> _thirdList;
    private readonly List<Student> _artStudents;
    private readonly List<Student> _scienceStudents;
    private readonly List<Student> _businessStudents;

    public ListExistsInAnotherUnitTests()
    {
        _firstList = new List<int> { 0, 1, 2, 3, 4 };
        _secondList = new List<int> { 5, 6, 7, 8, 9 };
        _thirdList = new List<int> { 0, 1, 2, 3, 5 };
        _artStudents = new List<Student>
        {
            new() { Id = 1, FirstName = "John", LastName = "Doe" },
            new() { Id = 2, FirstName = "Alice", LastName = "Lee" },
            new() { Id = 3, FirstName = "Christopher", LastName = "Davis" },
            new() { Id = 4, FirstName = "Sophia", LastName = "Martinez" },
            new() { Id = 5, FirstName = "Liam", LastName = "Thompson" },
            new() { Id = 6, FirstName = "Olivia", LastName = "Anderson" },
            new() { Id = 7, FirstName = "Emily", LastName = "Johnson"}
        };
        _businessStudents = new() 
        { 
            new Student { Id = 1, FirstName = "Noah", LastName = "Garcia" },
            new Student { Id = 2, FirstName = "Isabella", LastName = "Taylor" },
            new Student { Id = 3, FirstName = "Mason", LastName = "Robinson" },
            new Student { Id = 4, FirstName = "Mia", LastName = "Smith" },
            new Student { Id = 5, FirstName = "Sophia", LastName = "Martinez" },
            new Student { Id = 6, FirstName = "Jacob", LastName = "Hernandez" },
            new Student { Id = 7, FirstName = "Harper", LastName = "White" },
            new Student { Id = 8, FirstName = "Aiden", LastName = "Brown" } 
        };
        _scienceStudents = new() 
        {
            new Student { Id = 1, FirstName = "John", LastName = "Doe" },
            new Student { Id = 2, FirstName = "Alice", LastName = "Lee" },
            new Student { Id = 3, FirstName = "Ethan", LastName = "Wilson" },
            new Student { Id = 4, FirstName = "Christopher", LastName = "Davis" },
            new Student { Id = 5, FirstName = "Liam", LastName = "Thompson" },
            new Student { Id = 6, FirstName = "Olivia", LastName = "Anderson" },
            new Student { Id = 7, FirstName = "Ava", LastName = "Miller" } 
        };
    }

    [TestMethod]
    public void GivenTwoLists_WhenComparedUsingIntersect_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareListsExamples.CompareListUsingIntersect(_firstList, _thirdList));
        Assert.IsFalse(CompareListsExamples.CompareListUsingIntersect(_firstList, _secondList));
    }

    [TestMethod]
    public void GivenTwoLists_WhenComparedUsingIteration_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareListsExamples.CompareListUsingIteration(_firstList, _thirdList));
        Assert.IsFalse(CompareListsExamples.CompareListUsingIteration(_firstList, _secondList));
    }

    [TestMethod]
    public void GivenTwoLists_WhenComparedUsingAnyContains_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareListsExamples.CompareListUsingAnyContains(_firstList, _thirdList));
        Assert.IsFalse(CompareListsExamples.CompareListUsingAnyContains(_firstList, _secondList));
    }

    [TestMethod]
    public void GivenTwoLists_WhenComparedUsingExcept_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareListsExamples.CompareListUsingExcept(_firstList, _thirdList));
        Assert.IsFalse(CompareListsExamples.CompareListUsingExcept(_firstList, _secondList));
    }

    [TestMethod]
    public void GivenTwoLists_WhenComparedUsingWhereAny_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareListsExamples.CompareListUsingWhereAny(_firstList, _thirdList));
        Assert.IsFalse(CompareListsExamples.CompareListUsingWhereAny(_firstList, _secondList));
    }

    [TestMethod]
    public void GivenTwoStudentLists_WhenComparedUsingIntersect_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareStudentsExamples.CompareStudentsUsingIntersect(_artStudents, _scienceStudents));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingIntersect(_scienceStudents, _businessStudents));
    }

    [TestMethod]
    public void GivenTwoStudentLists_WhenComparedUsingIteration_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareStudentsExamples.CompareStudentsUsingIteration(_artStudents, _scienceStudents));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingIteration(_scienceStudents, _businessStudents));
    }

    [TestMethod]
    public void GivenTwoStudentLists_WhenComparedUsingAnyContains_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareStudentsExamples.CompareStudentsUsingAnyContains(_artStudents, _scienceStudents));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingAnyContains(_scienceStudents, _businessStudents));
    }

    [TestMethod]
    public void GivenTwoStudentLists_WhenComparedUsingExcept_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareStudentsExamples.CompareStudentsUsingExcept(_artStudents, _scienceStudents));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingExcept(_scienceStudents, _businessStudents));
    }

    [TestMethod]
    public void GivenTwoStudentLists_WhenComparedUsingWhereAny_ValidateCorrectResults()
    {
        Assert.IsTrue(CompareStudentsExamples.CompareStudentsUsingWhereAny(_artStudents, _scienceStudents));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingWhereAny(_scienceStudents, _businessStudents));
    }

    [TestMethod]
    public void GivenListSize_WhenMiddleElementOptionSelected_ValidateCorrectResults()
    {
        var testList = CompareListsMethods.GenerateIntegerList(false, true, 100, 100);

        Assert.AreEqual(100, testList.Count);
        Assert.AreEqual(50, testList[50]);
    }

    [TestMethod]
    public void GivenListSize_WhenReversedElementOptionSelected_ValidateCorrectResults()
    {
        var testList = CompareListsMethods.GenerateIntegerList(true, false, 100, 100);

        Assert.AreEqual(199, testList.First());
        Assert.AreEqual(100, testList.Last());
    }

    [TestMethod]
    public void GivenDuplicatesAndNoCommonItems_WhenComparedUsingExcept_ReturnsFalse()
    {
        var firstList = new List<int> { 1, 2, 3 };
        var secondList = new List<int> { 4, 4 };

        Assert.IsTrue(secondList.Except(firstList).Count() != secondList.Count);
        Assert.IsFalse(CompareListsExamples.CompareListUsingExcept(firstList, secondList));
    }

    [TestMethod]
    public void GivenNamesThatJoinToTheSameString_WhenComparedUsingIntersect_ReturnsFalse()
    {
        var firstList = new List<Student> { new() { Id = 1, FirstName = "Mary Ann", LastName = "Lee" } };
        var secondList = new List<Student> { new() { Id = 2, FirstName = "Mary", LastName = "Ann Lee" } };

        Assert.IsTrue(firstList
            .Select(student => $"{student.FirstName} {student.LastName}")
            .Intersect(secondList.Select(student => $"{student.FirstName} {student.LastName}"))
            .Any());
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingIntersect(firstList, secondList));
        Assert.IsFalse(CompareStudentsExamples.CompareStudentsUsingExcept(firstList, secondList));
    }

    [TestMethod]
    public void GivenTwoLists_WhenCheckedForAllItems_ValidateCorrectResults()
    {
        var subset = new List<int> { 3, 1, 1 };

        Assert.IsTrue(CompareListsExamples.ContainsAllUsingAll(subset, _firstList));
        Assert.IsTrue(CompareListsExamples.ContainsAllUsingExcept(subset, _firstList));
        Assert.IsTrue(CompareListsExamples.ContainsAllUsingHashSet(subset, _firstList));
        Assert.IsFalse(CompareListsExamples.ContainsAllUsingAll(_thirdList, _firstList));
        Assert.IsFalse(CompareListsExamples.ContainsAllUsingExcept(_thirdList, _firstList));
        Assert.IsFalse(CompareListsExamples.ContainsAllUsingHashSet(_thirdList, _firstList));
    }
}
