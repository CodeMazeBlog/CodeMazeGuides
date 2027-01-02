namespace Tests;

public class SerializeJsonFromPascalToCamelCaseUnitTest : IDisposable
{
    private const string PascalCaseDetails = """{"Width":50,"Length":100}""";
    private const string CamelCaseDetails = """{"width":50,"length":100}""";
    private const string CamelCaseHouse =
        """{"noOfRooms":2,"sizeInSqft":1000.0,"otherDetails":{"width":50,"length":100}}""";

    private static readonly JsonSerializerSettings CamelCaseSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver()
    };

    // JsonConvert.DefaultSettings is static, so every test has to leave it clean
    public void Dispose() => JsonConvert.DefaultSettings = null;

    [Fact]
    public void GivenHouse_WhenSerializedWithCamelCaseSettings_ThenJObjectKeysStayPascalCase()
    {
        var result = JsonConvert.SerializeObject(GetData(), CamelCaseSettings);

        Assert.Equal(
            """{"noOfRooms":2,"sizeInSqft":1000.0,"otherDetails":{"Width":50,"Length":100}}""",
            result);
    }

    [Fact]
    public void GivenHouse_WhenConvertToCamelIsUsed_ThenAllKeysAreCamelCase()
    {
        var converted = FormatJson.ConvertToCamel(JObject.FromObject(GetData()));

        Assert.Equal(CamelCaseHouse, JsonConvert.SerializeObject(converted));
    }

    [Fact]
    public void GivenNestedObjectsAndArrays_WhenConvertToCamelIsUsed_ThenOnlyTheKeysChange()
    {
        var source = JObject.Parse("""{"Rooms":[{"Name":"Kitchen","Tags":["North",null]}],"Prices":{"USD":1}}""");

        var converted = FormatJson.ConvertToCamel(source);

        Assert.Equal(
            """{"rooms":[{"name":"Kitchen","tags":["North",null]}],"prices":{"usd":1}}""",
            converted.ToString(Formatting.None));
    }

    [Fact]
    public void GivenKeysThatDifferOnlyInCase_WhenConvertToCamelIsUsed_ThenTheLastValueWins()
    {
        var source = JObject.Parse("""{"Width":50,"width":60}""");

        var converted = FormatJson.ConvertToCamel(source);

        Assert.Equal("""{"width":60}""", converted.ToString(Formatting.None));
    }

    [Fact]
    public void GivenCamelCaseSerializer_WhenJObjectIsCreated_ThenKeysAreCamelCase()
    {
        var details = JObject.FromObject(GetMeasurement(), JsonSerializer.Create(CamelCaseSettings));

        Assert.Equal(CamelCaseDetails, details.ToString(Formatting.None));
    }

    [Fact]
    public void GivenDefaultSettings_WhenHouseIsCreatedAfterThem_ThenAllKeysAreCamelCase()
    {
        JsonConvert.DefaultSettings = () => CamelCaseSettings;

        Assert.Equal(CamelCaseHouse, JsonConvert.SerializeObject(GetData()));
    }

    [Fact]
    public void GivenDefaultSettings_WhenJObjectWasCreatedBeforeThem_ThenKeysStayPascalCase()
    {
        var details = JObject.FromObject(GetMeasurement());

        JsonConvert.DefaultSettings = () => CamelCaseSettings;

        Assert.Equal(PascalCaseDetails, JsonConvert.SerializeObject(details));
    }

    [Fact]
    public void GivenDefaultSettings_WhenJObjectIsParsed_ThenKeysStayPascalCase()
    {
        JsonConvert.DefaultSettings = () => CamelCaseSettings;

        var details = JObject.Parse(PascalCaseDetails);

        Assert.Equal(PascalCaseDetails, JsonConvert.SerializeObject(details));
    }

    private static Measurement GetMeasurement() => new() { Width = 50, Length = 100 };

    private static House GetData()
    {
        return new House
        {
            SizeInSqft = 1000,
            NoOfRooms = 2,
            OtherDetails = JObject.FromObject(GetMeasurement())
        };
    }
}
