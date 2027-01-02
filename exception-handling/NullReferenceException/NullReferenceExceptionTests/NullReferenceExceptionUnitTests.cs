using NullReference;

namespace NullReferenceExceptionTests;

[TestClass]
public class NullReferenceExceptionUnitTests
{
    [TestMethod]
    public void GivenAListObject_WhenNotInstantiated_VerifyThrowsNullReferenceException()
    {
        var studentObj = new ExceptionMethods();

        Assert.ThrowsExactly<NullReferenceException>(() => studentObj.StudentList());
    }

    [TestMethod]
    public void GivenAListObject_WhenInstantiatedCorrectly_VerifyReturnsListValues()
    {
        var studentObj = new ExceptionMethods();

        var studentList = studentObj.FixedStudentList();
        var student = "John Doe";

        Assert.IsNotNull(studentList);
        Assert.IsInstanceOfType(studentList, typeof(List<string>));
        CollectionAssert.Contains(studentList, student);
    }

    [TestMethod]
    public void GivenAnArray_WhenNotInstantiated_VerifyThrowsNullReferenceException()
    {
        var arrayObj = new ExceptionMethods();

        Assert.ThrowsExactly<NullReferenceException>(() => arrayObj.RandomNumbers());
    }

    [TestMethod]
    public void GivenAnArray_WhenInstantiated_VerifyReturnsResults()
    {
        var arrayObj = new ExceptionMethods();

        var randomNumbers = arrayObj.FixedRandomNumbers();

        Assert.IsNotNull(randomNumbers);
        Assert.IsInstanceOfType(randomNumbers, typeof(int[]));
    }

    [TestMethod]
    public void GivenAnArray_WhenSearching_VerifyThrowsNullReferenceException()
    {
        var listObj = new ExceptionMethods();

        Assert.ThrowsExactly<NullReferenceException>(() => listObj.Teachers("Steve"));
    }

    [TestMethod]
    public void GivenAnArray_WhenSearching_VerifyReturnsString()
    {
        var listObj = new ExceptionMethods();

        var searchPerson = listObj.FixedTeachers("Steve");

        Assert.IsNotNull(searchPerson);
        Assert.IsInstanceOfType(searchPerson, typeof(string));
    }

    [TestMethod]
    public void GivenAnArray_WhenSearchingAnExistingName_VerifyReturnsTheName()
    {
        var listObj = new ExceptionMethods();

        var searchPerson = listObj.FixedTeachers("Mary");

        Assert.AreEqual("Mary", searchPerson);
    }

    [TestMethod]
    public void GivenAnArray_WhenSomeElementsNull_VerifyThrowsNullReferenceException()
    {
        var arrayObj = new ExceptionMethods();

        Assert.ThrowsExactly<NullReferenceException>(() => arrayObj.CapitalizeNames());
    }

    [TestMethod]
    public void GivenAnArray_WhenSomeElementsNull_VerifyReturnsStringArray()
    {
        var arrayObj = new ExceptionMethods();

        var capitalizedNames = arrayObj.FixedCapitalizeNames();

        Assert.IsNotNull(capitalizedNames);
        CollectionAssert.Contains(capitalizedNames, "JOHN");
    }

    [TestMethod]
    public void GivenAnArray_WhenUsingNullConditionalOperator_VerifyKeepsNullElements()
    {
        var arrayObj = new ExceptionMethods();

        var capitalizedNames = arrayObj.NullConditionalCapitalizeNames();

        CollectionAssert.AreEqual(
            new string?[] { "JOHN", "MARY", null, null, "ANDREW", "GRACE", "ASTON", "SHEILA" },
            capitalizedNames);
    }

    [TestMethod]
    public void GivenAMethod_WhenNullArgumentsPassed_VerifyThrowsNullReferenceException()
    {
        var namesObj = new ExceptionMethods();

        List<string>? currentPeople = null;

        Assert.ThrowsExactly<NullReferenceException>(() => namesObj.PopulateList(currentPeople));
    }

    [TestMethod]
    public void GivenAMethod_WhenNullArgumentsPassed_VerifyPopulatesList()
    {
        var namesObj = new ExceptionMethods();

        List<string>? currentPeople = null;
        var peopleList = namesObj.FixedPopulateList(currentPeople);

        Assert.IsNotNull(peopleList);
        CollectionAssert.Contains(peopleList, "Mary");
    }

    [TestMethod]
    public void GivenAMethod_WhenNullArgumentsPassedToCoalescingVersion_VerifyPopulatesList()
    {
        var namesObj = new ExceptionMethods();

        var peopleList = namesObj.CoalescedPopulateList(null);

        CollectionAssert.Contains(peopleList, "Mary");
    }

    [TestMethod]
    public void GivenANewStringArray_WhenReadingAnElement_VerifyThrowsNullReferenceException()
    {
        var namesObj = new ExceptionMethods();

        Assert.ThrowsExactly<NullReferenceException>(() => namesObj.UppercaseFirstName());
    }

    [TestMethod]
    public void GivenAGuardedMethod_WhenNullArgumentsPassed_VerifyThrowsArgumentNullException()
    {
        var namesObj = new ExceptionMethods();

        var exception = Assert.ThrowsExactly<ArgumentNullException>(() => namesObj.GuardedPopulateList(null!));

        Assert.AreEqual("peopleNames", exception.ParamName);
    }
}