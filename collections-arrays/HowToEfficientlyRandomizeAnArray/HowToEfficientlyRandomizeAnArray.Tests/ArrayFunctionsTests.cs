namespace HowToEfficientlyRandomizeAnArray.Tests;

public class ArrayFunctionsTests
{
    private readonly int[] _array;
    private const int ARRAY_SIZE = 1000;

    public ArrayFunctionsTests()
    {
        _array = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);
    }

    [Fact]
    public void WhenGetOrderedArrayIsInvoked_ThenOrderedArrayIsReturned()
    {
        // Act
        var array = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Assert
        Assert.Equal(Enumerable.Range(0, ARRAY_SIZE), array);
    }

    [Fact]
    public void WhenRandomizeWithRandomShuffleIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithRandomShuffle(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenRandomizeWithLinqShuffleIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithLinqShuffle(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenRandomizeWithOrderByAndGuidIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithOrderByAndGuid(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenRandomizeWithOrderByAndRandomIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithOrderByAndRandom(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenRandomizeWithFisherYatesIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithFisherYates(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenRandomizeWithFisherYatesCopiedArrayIsInvoked_ThenArrayIsRandomized()
    {
        // Arrange
        var orderedArray = ArrayFunctions.GetOrderedArray(ARRAY_SIZE);

        // Act
        var randomizedArray = ArrayFunctions.RandomizeWithFisherYatesCopiedArray(_array);

        // Assert
        Assert.NotEqual(orderedArray, randomizedArray);
        Assert.Equal(orderedArray, randomizedArray.Order());
    }

    [Fact]
    public void WhenCountOrdersIsInvoked_ThenEveryRunIsCounted()
    {
        // Act
        var counts = ArrayFunctions.CountOrders(ArrayFunctions.RandomizeWithRandomShuffle, 6000);

        // Assert
        Assert.Equal(6, counts.Count);
        Assert.Equal(6000, counts.Values.Sum());
    }
}