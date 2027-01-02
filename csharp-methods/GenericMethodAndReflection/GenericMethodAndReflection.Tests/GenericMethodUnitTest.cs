using System;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace GenericMethodAndReflection.Tests;

public class GenericMethodUnitTest
{
    [Fact]
    public void GivenGenericMethod_WhenDirectlyInvoked_ThenNeedsExplicitGenericType()
    {
        var builder = new CaptionBuilder();

        var caption1 = builder.ClassCaption<GoodsStore>();
        var caption2 = builder.ClassCaption<Stuff>();

        Assert.Equal("Goods Store", caption1);
        Assert.Equal("Employee", caption2);        
    }

    Type ResolveType(string shortCode)
    {
        return shortCode switch
        {
            "GDS" => typeof(GoodsStore),
            "EMP" => typeof(Stuff),
            _ => throw new ArgumentException($"Unknown short code: {shortCode}"),
        };
    }

    [Fact]
    public void GivenGenericMethod_WhenUsingReflection_ThenCanBeInvokedWithoutGenericType()
    {
        var type = ResolveType("GDS");

        // Below line does not compile
        // var directResult = new CaptionBuilder().ClassCaption<type>();

        var reflectedResult = new NonGenericCaptionBuilder().ClassCaption(type);

        Assert.Equal("Goods Store", reflectedResult);
    }

    [Fact]
    public void GivenGenericStaticMethod_WhenUsingReflection_ThenCanBeInvokedWithoutGenericType()
    {
        var type = ResolveType("GDS");

        var reflectedResult = NonGenericCaptionBuilder.StaticCaption(type);

        Assert.Equal("GOODSSTORE", reflectedResult);
    }

    [Fact]
    public void GivenGenericMethodWithMultipleGenericTypes_WhenUsingReflection_ThenCanBeInvokedWithoutGenericType()
    {
        var type1 = ResolveType("GDS");
        var type2 = ResolveType("EMP");

        var reflectedResult = new NonGenericCaptionBuilder().ParentChildCaption(type1, type2);

        Assert.Equal("Employee of Goods Store", reflectedResult);
    }

    [Fact]
    public void GivenGenericMethodWithParameters_WhenUsingReflection_ThenCanBeInvokedWithoutGenericType()
    {
        var store = new GoodsStore("Apex", "Street 12");

        var directResult = new CaptionBuilder().ObjectCaption(store);

        var reflectedResult = new NonGenericCaptionBuilder().ObjectCaption(store);

        Assert.Equal("Apex", directResult);
        Assert.Equal(directResult, reflectedResult);
    }


    [Fact]
    public void GivenGenericMethodWithOverloads_WhenUsingReflection_ThenCanInvokeSpecificOverload()
    {
        var store = new GoodsStore("Apex", "Street 12");
        var stuff = new Stuff("John", "Manager");

        var directResult = new CaptionBuilder().ComboCaption(stuff, store, true);

        var reflectedResult = new NonGenericCaptionBuilder().ComboCaption(stuff, store, true);

        Assert.Equal("JOHN (APEX)", directResult);
        Assert.Equal(directResult, reflectedResult);
    }

    [Fact]
    public void GivenGenericMethodWithConstraint_WhenInvokedWithWrongType_ThenFailsForConstraintViolation()
    {
        var type = typeof(GoodsStore);

        Assert.ThrowsAny<ArgumentException>(() => new NonGenericCaptionBuilder().RestrictedCaption(type));
    }

    [Fact]
    public void GivenGenericMethodWithConstraint_WhenInvokedWithWrongTypeHandling_ThenFailsWithAFriendlyException()
    {
        var type = typeof(GoodsStore);

        Assert.ThrowsAny<NotSupportedException>(() => new NonGenericCaptionBuilder().ImprovedRestrictedCaption(type));
    }

    [Fact]
    public void GivenGenericMethodWithOverloads_WhenResolvedByNameOnly_ThenLookupIsAmbiguous()
    {
        Assert.Throws<AmbiguousMatchException>(
            () => typeof(CaptionBuilder).GetMethod(nameof(CaptionBuilder.ComboCaption)));
    }

    [Fact]
    public void GivenGenericMethodWithOverloads_WhenResolvedBySignature_ThenInvokesThatOverload()
    {
        var store = new GoodsStore("Apex", "Street 12");
        var stuff = new Stuff("John", "Manager");

        var reflectedResult = new NonGenericCaptionBuilder().ComboCaptionBySignature(stuff, store, true);

        Assert.Equal("JOHN (APEX)", reflectedResult);
    }

    [Fact]
    public async Task GivenAsyncGenericMethod_WhenUsingReflection_ThenReturnedTaskCanBeAwaited()
    {
        var type = ResolveType("GDS");

        var reflectedResult = await new NonGenericCaptionBuilder().ClassCaptionAsync(type);

        Assert.Equal("Goods Store", reflectedResult);
    }

    [Fact]
    public void GivenObjectArgument_WhenCastToDynamic_ThenCanBeInvokedWithoutReflection()
    {
        object store = new GoodsStore("Apex", "Street 12");

        string? dynamicResult = new CaptionBuilder().ObjectCaption((dynamic)store);

        Assert.Equal("Apex", dynamicResult);
    }

    [Fact]
    public void GivenGenericMethodThatThrows_WhenUsingReflection_ThenExceptionIsWrapped()
    {
        var namelessStore = new GoodsStore(null, "Street 12");

        var exception = Assert.Throws<TargetInvocationException>(
            () => new NonGenericCaptionBuilder().RequiredCaption(namelessStore));

        Assert.IsType<InvalidOperationException>(exception.InnerException);
    }

    [Fact]
    public void GivenGenericMethodThatThrows_WhenWrappingIsOff_ThenOriginalExceptionIsThrown()
    {
        var namelessStore = new GoodsStore(null, "Street 12");

        Assert.Throws<InvalidOperationException>(
            () => new NonGenericCaptionBuilder().UnwrappedRequiredCaption(namelessStore));
    }

    string? ResolveCaption(string shortCode)
    {
        var builder = new CaptionBuilder();

        return shortCode switch
        {
            "GDS" => builder.ClassCaption<GoodsStore>(),
            "EMP" => builder.ClassCaption<Stuff>(),
            _ => throw new ArgumentException($"Unknown short code: {shortCode}"),
        };
    }

    [Fact]
    public void GivenKnownSetOfTypes_WhenUsingSwitch_ThenNoReflectionIsNeeded()
    {
        Assert.Equal("Goods Store", ResolveCaption("GDS"));
        Assert.Equal("Employee", ResolveCaption("EMP"));
    }
}
