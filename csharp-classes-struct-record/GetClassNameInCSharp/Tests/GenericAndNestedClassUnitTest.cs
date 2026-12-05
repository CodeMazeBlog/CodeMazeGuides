namespace Tests;

public class GenericAndNestedClassUnitTest
{
    [Fact]
    public void GivenGenericClass_WhenTypeOfNameInvoked_ThenReturnNameWithArity()
    {
        // Act
        var className = typeof(Garage<Car>).Name;

        // Assert
        Assert.Equal("Garage`1", className);
    }

    [Fact]
    public void GivenGenericClass_WhenNameOfInvoked_ThenReturnNameWithoutArity()
    {
        // Act
        var className = nameof(Garage<Car>);

        // Assert
        Assert.Equal("Garage", className);
    }

    [Fact]
    public void GivenNestedClass_WhenTypeOfNameInvoked_ThenReturnEngine()
    {
        // Act
        var className = typeof(Car.Engine).Name;

        // Assert
        Assert.Equal("Engine", className);
    }

    [Fact]
    public void GivenNestedClass_WhenTypeOfFullNameInvoked_ThenReturnNameWithPlusSign()
    {
        // Act
        var className = typeof(Car.Engine).FullName;

        // Assert
        Assert.Equal("GetClassNameInCSharp.Car+Engine", className);
    }

    [Fact]
    public void GivenCarInstance_WhenToStringInvoked_ThenReturnFullName()
    {
        // Arrange
        var car = new Car();

        // Act
        var text = car.ToString();

        // Assert
        Assert.Equal("GetClassNameInCSharp.Car", text);
    }
}
