using GetListOfProperties;
using GetListOfProperties.Entity;
using System.Reflection;

namespace Tests;

public class Tests
{
    private readonly PropertiesRetriever _propertiesRetriever;

    public Tests()
    {
        _propertiesRetriever = new();
    }

    [Fact]
    public void GivenPersonObject_WhenCallTheRetrievePropertiesMethod_ThenReturnPropertiesInfo()
    {
        var person = new Person();

        var properties = _propertiesRetriever.RetrieveProperties(person);

        Assert.NotNull(properties);
        Assert.Equal(3, properties.Length);
        Assert.Contains(properties, x => x.Name == "FirstName");
        Assert.Contains(properties, x => x.Name == "LastName");
        Assert.Contains(properties, x => x.Name == "Age");
    }

    [Fact]
    public void GivenAnUserObject_WhenCallTheRetrievePropertiesWithFilterMethod_ThenReturnPublicPropertiesInfo()
    {
        var user = new User();

        var flags = BindingFlags.Instance | BindingFlags.Public;

        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(user, flags);

        Assert.NotNull(properties);
        Assert.Equal(4, properties.Length);
        Assert.Contains(properties, x => x.Name == "FirstName");
        Assert.Contains(properties, x => x.Name == "LastName");
        Assert.Contains(properties, x => x.Name == "Age");
        Assert.Contains(properties, x => x.Name == "Email");
    }

    [Fact]
    public void GivenAnUserObject_WhenCallTheRetrievePropertiesWithFilterMethod_ThenReturnPublicNonPublicPropertiesInfo()
    {
        var user = new User();

        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(user, flags);

        Assert.NotNull(properties);
        Assert.Equal(5, properties.Length);
        Assert.Contains(properties, x => x.Name == "FirstName");
        Assert.Contains(properties, x => x.Name == "LastName");
        Assert.Contains(properties, x => x.Name == "Age");
        Assert.Contains(properties, x => x.Name == "Email");
        Assert.Contains(properties, x => x.Name == "Password");
    }

    [Fact]
    public void GivenAnUserObject_WhenCallTheRetrievePropertiesWithFilterMethod_ThenReturnNonPublicPropertiesInfo()
    {
        var user = new User();

        var flags = BindingFlags.Instance | BindingFlags.NonPublic;

        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(user, flags);

        Assert.NotNull(properties);
        Assert.Single(properties);
        Assert.Contains(properties, x => x.Name == "Password");
    }

    [Fact] 
    public void GivenAnUserObject_WhenCallTheRetrieveParentClassPropertiesWithFilter_ThenReturnPublicPropertiesInfo()
    {
        var user = new User();

        var flags = BindingFlags.Instance | BindingFlags.Public;

        var properties = _propertiesRetriever.RetrieveParentClassPropertiesWithFilter(user, flags);

        Assert.NotNull(properties);
        Assert.Equal(3, properties.Length);
        Assert.Contains(properties, x => x.Name == "FirstName");
        Assert.Contains(properties, x => x.Name == "LastName");
        Assert.Contains(properties, x => x.Name == "Age");
    }

    [Fact]
    public void GivenPersonType_WhenCallGetPropertiesOnTypeof_ThenReturnSamePropertiesAsInstance()
    {
        var fromType = typeof(Person).GetProperties().Select(x => x.Name);
        var fromInstance = _propertiesRetriever.RetrieveProperties(new Person()).Select(x => x.Name);

        Assert.Equal(fromInstance.Order(), fromType.Order());
    }

    [Fact]
    public void GivenConfigurationObject_WhenCallTheRetrievePropertiesMethod_ThenReturnStaticAndInstanceProperties()
    {
        var properties = _propertiesRetriever.RetrieveProperties(new Configuration());

        Assert.Equal(2, properties.Length);
        Assert.Contains(properties, x => x.Name == "StaticProperty");
        Assert.Contains(properties, x => x.Name == "NonStaticProperty");
    }

    [Fact]
    public void GivenAnUserObject_WhenCallWithoutInstanceOrStaticFlag_ThenReturnEmpty()
    {
        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(new User(), BindingFlags.Public);

        Assert.Empty(properties);
    }

    [Fact]
    public void GivenAnUserObject_WhenCallWithDeclaredOnly_ThenReturnOnlyUserProperties()
    {
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(new User(), flags);

        Assert.Equal(2, properties.Length);
        Assert.Contains(properties, x => x.Name == "Email");
        Assert.Contains(properties, x => x.Name == "Password");
    }

    [Fact]
    public void GivenAnObjectWithoutBaseType_WhenCallTheRetrieveParentClassPropertiesWithFilter_ThenReturnEmpty()
    {
        var properties = _propertiesRetriever.RetrieveParentClassPropertiesWithFilter(new object(), BindingFlags.Instance | BindingFlags.Public);

        Assert.Empty(properties);
    }

    [Fact]
    public void GivenACarObject_WhenCallWithNonPublic_ThenBaseClassPrivatePropertyIsMissing()
    {
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        var properties = _propertiesRetriever.RetrievePropertiesWithFilter(new Car(), flags);

        Assert.Equal(3, properties.Length);
        Assert.Contains(properties, x => x.Name == "Doors");
        Assert.Contains(properties, x => x.Name == "Wheels");
        Assert.Contains(properties, x => x.Name == "Model");
        Assert.DoesNotContain(properties, x => x.Name == "Vin");
    }

    [Fact]
    public void GivenACarObject_WhenCallTheRetrieveParentClassPropertiesWithFilter_ThenBaseClassPrivatePropertyIsReturned()
    {
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        var properties = _propertiesRetriever.RetrieveParentClassPropertiesWithFilter(new Car(), flags);

        Assert.Equal(3, properties.Length);
        Assert.Contains(properties, x => x.Name == "Vin");
        Assert.Contains(properties, x => x.Name == "Wheels");
        Assert.Contains(properties, x => x.Name == "Model");
    }
}
