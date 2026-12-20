using LinqWhereMethod;
using LinqWhereMethod.Models;
using Microsoft.EntityFrameworkCore;

namespace TestLinqWhereMethod;

public class UnitTests
{
    [Fact]
    public void GivenAListOfNumbers_WhenFiltering_ThenReturnEvenNumbers()
    {
        // Arrange & Act
        var evenNumbers = Helper.GetEvenNumbers();

        // Assert
        Assert.All(evenNumbers, n => Assert.True(n % 2 == 0));
    }

    [Fact]
    public void GivenAListOfNumbers_WhenFilteringWithQuerySyntax_ThenReturnSameEvenNumbers()
    {
        // Arrange & Act
        var evenNumbers = Helper.GetEvenNumbers();
        var evenNumbersFromQuery = Helper.GetEvenNumbersWithQuerySyntax();

        // Assert
        Assert.Equal(evenNumbers, evenNumbersFromQuery);
    }

    [Fact]
    public void GivenAWhereQuery_WhenSourceChangesBeforeEnumeration_ThenResultIncludesNewElements()
    {
        // Arrange
        List<int> numbers = [1, 2, 3, 4];
        var evens = numbers.Where(x => x % 2 == 0);

        // Act
        numbers.Add(6);
        var firstResult = evens.ToList();
        numbers.Add(8);
        var secondResult = evens.ToList();

        // Assert
        Assert.Equal(new List<int> { 2, 4, 6 }, firstResult);
        Assert.Equal(new List<int> { 2, 4, 6, 8 }, secondResult);
    }

    [Fact]
    public void GivenAListOfNumbers_WhenFiltering_ThenReturnOddNumbers()
    {
        // Arrange & Act
        var oddNumbers = Helper.GetOddNumbers();

        // Assert
        Assert.All(oddNumbers, n => Assert.True(n % 2 != 0));
    }

    [Fact]
    public void GivenPeopleRecordsInDatabase_WhenFiltering_ThenReturnPeopleBornFrom1974()
    {
        // Arrange
        ApplicationContext context = GetMemoryContext();
        context.Database.EnsureCreated();

        // Act           
        var peopleBornFrom1974 = Helper.GetPeopleBornFrom1974(context);

        // Assert
        Assert.All(peopleBornFrom1974, p => Assert.True(p.BirthDate.Year >= 1974));
        Assert.Collection(peopleBornFrom1974, item => Assert.Contains("JACKSON Colleen", $"{item.LastName} {item.FirstName}"),
                                                       item => Assert.Contains("RICHARD Dan", $"{item.LastName} {item.FirstName}"));
        Assert.Equal(2, peopleBornFrom1974.Count);
    }

    [Fact]
    public void GivenPeopleRecordsInDatabase_WhenFiltering_ThenReturnPeopleBornBefore1974AndLivingInNancy()
    {
        // Arrange
        ApplicationContext context = GetMemoryContext();
        context.Database.EnsureCreated();

        // Act
        var peopleBornBefore1974LivingInNancy = Helper.GetPeopleUsingChainingWhereOperators(context);

        // Assert
        Assert.All(peopleBornBefore1974LivingInNancy, p => Assert.True(p.BirthDate.Year < 1974 && p.Address.City.Equals("NANCY")));
        Assert.Single(peopleBornBefore1974LivingInNancy);
    }

    [Fact]
    public void GivenPeopleRecordsInDatabase_WhenFiltering_ThenReturnPeopleWithAustralianShepherdPet()
    {
        // Arrange
        ApplicationContext context = GetMemoryContext();
        context.Database.EnsureCreated();

        // Act
        var peopleWithAustralianShepherdPetUsingNestedOperators = Helper.GetPeopleUsingNestedWhereOperators(context);
        var peopleWithAustralianShepherdPetUsingExpression = Helper.GetPeopleUsingExpression(context);


        // Assert
        Assert.Collection(peopleWithAustralianShepherdPetUsingNestedOperators, item => Assert.Contains("RICHARD Dan", $"{item.LastName} {item.FirstName}"));
        Assert.Single(peopleWithAustralianShepherdPetUsingNestedOperators);

        Assert.Collection(peopleWithAustralianShepherdPetUsingExpression, item => Assert.Contains("RICHARD Dan", $"{item.LastName} {item.FirstName}"));
        Assert.Single(peopleWithAustralianShepherdPetUsingExpression);
    }

    [Fact]
    public void GivenPeopleRecordsInDatabase_WhenFilteringWithFunc_ThenReturnSamePeopleAsExpression()
    {
        // Arrange
        ApplicationContext context = GetMemoryContext();
        context.Database.EnsureCreated();

        // Act
        var peopleFilteredOnTheClient = Helper.GetPeopleBornFrom1974OnTheClient(context);
        var peopleFilteredInTheQuery = Helper.GetPeopleBornFrom1974(context);

        // Assert
        Assert.Equal(peopleFilteredInTheQuery.Select(p => p.Id), peopleFilteredOnTheClient.Select(p => p.Id));
        Assert.Equal(2, peopleFilteredOnTheClient.Count);
    }

    public static ApplicationContext GetMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationContext>()
        .UseInMemoryDatabase(databaseName: "PeopleDatabase")
        .Options;
        return new ApplicationContext(options);
    }
}