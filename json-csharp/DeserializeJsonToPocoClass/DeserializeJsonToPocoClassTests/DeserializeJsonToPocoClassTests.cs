using System.Text.Json;
using DeserializeJsonToPocoClass;
using DeserializeJsonToPocoClass.POCO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NewtonsoftJson = Newtonsoft.Json;

namespace DeserializeJsonToPocoClassTests;

[TestClass]
public class DeserializeJsonToPocoClassTests
{
    private const string IncompleteJson = """{ "make": "Honda", "year": 2015 }""";

    [TestMethod]
    public void WhenRunningMain_ThenJsonIsDeserialized()
    {
        Program.Main();

        AssertHondaCivic(Program.DeserializedJsonCar);
        AssertHondaCivic(Program.NewtonsoftDeserializedJsonCar);
    }

    [TestMethod]
    public void WhenKeyIsMissing_ThenPropertyKeepsItsDefaultValue()
    {
        var car = JsonSerializer.Deserialize<Car>(IncompleteJson);

        Assert.IsNotNull(car);
        Assert.IsNull(car.Model);
    }

    [TestMethod]
    public void WhenRequiredKeyIsMissing_ThenSystemTextJsonThrows()
    {
        var exception = Assert.ThrowsExactly<JsonException>(
            () => JsonSerializer.Deserialize<StrictCar>(IncompleteJson, JsonSerializerOptions.Web));

        StringAssert.Contains(exception.Message, "'model'");
    }

    [TestMethod]
    public void WhenRequiredKeyIsMissing_ThenNewtonsoftJsonLeavesNull()
    {
        var car = NewtonsoftJson.JsonConvert.DeserializeObject<StrictCar>(IncompleteJson);

        Assert.IsNotNull(car);
        Assert.IsNull(car.Model);
    }

    [TestMethod]
    public void WhenUsingWebOptions_ThenCamelCaseKeysMatchWithoutAttributes()
    {
        const string json = """{ "make": "Honda", "model": "Civic", "year": 2015, "features": ["ABS"] }""";

        var car = JsonSerializer.Deserialize<StrictCar>(json, JsonSerializerOptions.Web);

        Assert.IsNotNull(car);
        Assert.AreEqual("Honda", car.Make);
        Assert.AreEqual("Civic", car.Model);
        Assert.AreEqual(2015, car.Year);
        CollectionAssert.AreEqual(new[] { "ABS" }, car.Features.ToArray());
    }

    private static void AssertHondaCivic(Car? car)
    {
        Assert.IsNotNull(car);
        Assert.AreEqual("Honda", car.Make);
        Assert.AreEqual("Civic", car.Model);
        Assert.AreEqual(2015, car.Year);
        CollectionAssert.AreEqual(new[] { "ABS", "Automatic locks", "Power windows" }, car.Features?.ToArray());
    }
}
