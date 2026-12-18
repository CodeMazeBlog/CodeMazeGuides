namespace Tests;

public class ElectricCarUnitTest
{
    [Fact]
    public void GivenElectricCarInstance_WhenDisplayClassNameWithGetTypeInvoked_ThenReturnElectricCar()
    {
        // Arrange
        Car car = new ElectricCar();

        // Act
        var className = car.DisplayClassNameWithGetType();

        // Assert
        Assert.Equal("ElectricCar", className);
    }

    [Fact]
    public void GivenElectricCarInstance_WhenDisplayClassNameWithTypeOfInvoked_ThenReturnCar()
    {
        // Arrange
        Car car = new ElectricCar();

        // Act
        var className = car.DisplayClassNameWithTypeOf();

        // Assert
        Assert.Equal("Car", className);
    }

    [Fact]
    public void GivenElectricCarInstance_WhenDisplayClassNameWithNameOfInvoked_ThenReturnCar()
    {
        // Arrange
        Car car = new ElectricCar();

        // Act
        var className = car.DisplayClassNameWithNameOf();

        // Assert
        Assert.Equal("Car", className);
    }

    [Fact]
    public void GivenElectricCarInstance_WhenDisplayClassNameWithReflectionInvoked_ThenReturnCar()
    {
        // Arrange
        Car car = new ElectricCar();

        // Act
        var className = car.DisplayClassNameWithReflection();

        // Assert
        Assert.Equal("Car", className);
    }
}
