using Microsoft.VisualStudio.TestTools.UnitTesting;
using SerializeObjectToQueryString;
using System.Globalization;

namespace SerializeObjectToQueryStringUnitTests;

[TestClass]
public class QueryStringSerializerUnitTests
{
    private const string BaseApiUrl = "https://test.com";

    [TestMethod]
    public void WhenSerializingObjectToQueryStringUsingReflection_ThenCorrectApiUrlIsBuilt()
    {
        //Arrange
        var expectedApiUrl = $"{BaseApiUrl}?Author=George+Orwell&Language=English";

        //Act
        var result = QueryStringSerializer.CreateURLWithBookAsQueryParamsUsingReflection(BaseApiUrl, new Book());

        //Assert
        Assert.AreEqual(expectedApiUrl, result);
    }

    [TestMethod]
    public void WhenSerializingObjectToQueryStringUsingNewtosnsoftJson_ThenCorrectApiUrlIsBuilt()
    {
        //Arrange
        var expectedApiUrl = $"{BaseApiUrl}?Author=George+Orwell&Language=English";

        //Act
        var result = QueryStringSerializer.CreateURLWithBookAsQueryParamsUsingNewtonsoftJson(BaseApiUrl, new Book());

        //Assert
        Assert.AreEqual(expectedApiUrl, result);
    }

    [TestMethod]
    public void WhenSerializingNestedObjectToQueryString_ThenCorrectApiUrlIsBuilt()
    {
        //Arrange
        var expectedApiUrl =
            $"{BaseApiUrl}?Name=Laptop&Category=Electronics&Manufacturer.Location=Silicon+Valley&Manufacturer.Distributor.Name=TechDistributors";

        //Act
        var result = QueryStringSerializer.CreateURLWithProductAsQueryParams(BaseApiUrl, new Product());

        //Assert
        Assert.AreEqual(expectedApiUrl, result);
    }

    [TestMethod]
    public void WhenSerializingObjectContainsArrayToQueryString_ThenCorrectApiUrlIsBuilt()
    {
        //Arrange
        var expectedApiUrl =
            $"{BaseApiUrl}?FirstName=Smith&Age=25&Hobbies%5b0%5d=Reading&Hobbies%5b1%5d=Traveling&Hobbies%5b2%5d=Gaming&Address.Country=Australia";

        //Act
        var result = QueryStringSerializer.CreateURLWithPersonAsQueryParams(BaseApiUrl, new Person());

        //Assert
        Assert.AreEqual(expectedApiUrl, result);
    }

    [TestMethod]
    public void WhenNestedObjectIsNull_ThenItIsLeftOutOfTheUrl()
    {
        //Arrange
        var product = new Product { Manufacturer = null! };

        //Act
        var result = QueryStringSerializer.CreateURLWithProductAsQueryParams(BaseApiUrl, product);

        //Assert
        Assert.AreEqual($"{BaseApiUrl}?Name=Laptop&Category=Electronics", result);
    }

    [TestMethod]
    public void WhenSerializingPersonUsingSystemTextJson_ThenSameQueryStringAsReflection()
    {
        //Arrange
        var expectedApiUrl = QueryStringSerializer.CreateURLWithPersonAsQueryParams(BaseApiUrl, new Person());

        //Act
        var result = QueryStringSerializer.ToQueryStringUsingSystemTextJson(new Person());

        //Assert
        Assert.AreEqual(expectedApiUrl, $"{BaseApiUrl}?{result}");
    }

    [TestMethod]
    public void WhenSerializingListOfObjectsUsingSystemTextJson_ThenEveryPropertyIsWritten()
    {
        //Arrange
        var order = new { Addresses = new List<Address> { new(), new() { Country = "Chile" } } };

        //Act
        var result = QueryStringSerializer.ToQueryStringUsingSystemTextJson(order);

        //Assert
        Assert.AreEqual("Addresses%5b0%5d.Country=Australia&Addresses%5b1%5d.Country=Chile", result);
    }

    [TestMethod]
    public void WhenCollectionHasNullElementUsingSystemTextJson_ThenIndexesHaveNoGap()
    {
        //Arrange
        var person = new { Hobbies = new[] { "Reading", null, "Gaming" } };

        //Act
        var result = QueryStringSerializer.ToQueryStringUsingSystemTextJson(person);

        //Assert
        Assert.AreEqual("Hobbies%5b0%5d=Reading&Hobbies%5b1%5d=&Hobbies%5b2%5d=Gaming", result);
    }

    [TestMethod]
    public void WhenCurrentCultureIsGerman_ThenNumbersAndDatesStayInvariant()
    {
        //Arrange
        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

        try
        {
            //Act
            var result = QueryStringSerializer.ToQueryStringUsingSystemTextJson(
                new { Price = 1234.5m, Published = new DateTime(2026, 3, 4) });

            //Assert
            Assert.AreEqual("Price=1234.5&Published=2026-03-04T00%3a00%3a00", result);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
