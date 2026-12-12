using GenericListOfAnonymousTypes;
using Microsoft.CSharp.RuntimeBinder;

namespace GenericListOfAnonymousTypesTests;

[TestClass]
public class GenericListUnitTests
{
    object[] _inputObject = GenericListOfAnonymousTypesExamples.GenerateRandomAnonymousObject();

    [TestMethod]
    public void GivenStronglyTypedList_WhenFilteredByAge_ThenReturnsMatchingNames()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GetNamesOfPeopleOlderThan30();

        CollectionAssert.AreEqual(new List<string> { "Patrick", "Marley", "John" }, actualOutput);
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenToListMethodInvoked_ThenValidateListCreated()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingToList(_inputObject);

        Assert.IsInstanceOfType(actualOutput, typeof(List<object>));
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenDynamicUsed_ThenValidateListCreated()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingDynamic(_inputObject);

        Assert.IsInstanceOfType(actualOutput, typeof(List<dynamic>));
    }

    [TestMethod]
    public void GivenDynamicList_WhenPropertyReadFromAnotherAssembly_ThenThrowsRuntimeBinderException()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingDynamic(_inputObject);

        Assert.ThrowsExactly<RuntimeBinderException>(() => { string name = actualOutput[0].Name; });
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenObjectUsed_ThenValidateListCreated()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingObject(_inputObject);

        Assert.IsInstanceOfType(actualOutput, typeof(List<object>));
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenLinqUsed_ThenValidateListCreated()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateListOfAnonymousTypesUsingLINQ();

        Assert.IsInstanceOfType(actualOutput, typeof(List<object>));
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenGenericsUsed_ThenValidateListCreated()
    {
        var actualOutput = GenericMethod.CreateGenericList(_inputObject);

        Assert.IsInstanceOfType(actualOutput, typeof(List<object>));
    }

    [TestMethod]
    public void GivenAnonymousObject_WhenGenerateSampleAnonymousTypeMethodInvoked_ThenValidateListCreated()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GenerateRandomAnonymousObject();

        Assert.IsInstanceOfType(actualOutput, typeof(object[]));
    }

    [TestMethod]
    public void GivenTupleList_WhenCreated_ThenKeepsNamedElements()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GetPeopleAsTuples();

        Assert.AreEqual("Mary", actualOutput[1].Name);
        Assert.AreEqual(25, actualOutput[1].Age);
    }

    [TestMethod]
    public void GivenRecordList_WhenCreated_ThenKeepsProperties()
    {
        var actualOutput = GenericListOfAnonymousTypesExamples.GetPeopleAsRecords();

        Assert.AreEqual(new Person("Marley", 40), actualOutput[2]);
    }
}
