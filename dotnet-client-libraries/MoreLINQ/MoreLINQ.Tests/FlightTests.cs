namespace ExpandingLINQwithMoreLINQ.Tests;

public class FlightTests
{
    private readonly DateTime _departureTime = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void GivenValidParameters_WhenConstructorIsInvoked_ThenValidFlightIsReturned()
    {
        var flight = CreateFlight();

        Assert.Equal(1, flight.FlightNumber);
        Assert.Equal("Sofia, Bulgaria", flight.DepartureCity);
        Assert.Equal("Nis, Serbia", flight.ArrivalCity);
        Assert.Equal(_departureTime, flight.DepartureTime);
        Assert.Equal(_departureTime.AddHours(1), flight.ArrivalTime);
        Assert.Empty(flight.Tickets);
    }

    [Theory]
    [InlineData(30, 31)]
    [InlineData(49, 50)]
    [InlineData(50, 50)]
    public void WhenAddTicketIsInvoked_ThenTicketIsAddedOnlyIfThereAreFreeSeats(int ticketCount, int expected)
    {
        var flight = CreateFlight(ticketCount);

        flight.AddTicket(CreateTicket(100, 50m));

        Assert.Equal(expected, flight.Tickets.Count);
    }

    [Fact]
    public void GivenTicketsWithTheSamePrice_WhenGetCheapestTicketsIsInvoked_ThenAllOfThemAreReturned()
    {
        var flight = CreateFlight();
        flight.AddTicket(CreateTicket(1, 80m));
        flight.AddTicket(CreateTicket(2, 50m));
        flight.AddTicket(CreateTicket(3, 120m));
        flight.AddTicket(CreateTicket(4, 50m));

        var numbers = flight.GetCheapestTickets().Select(t => t.TicketNumber);

        Assert.Equal([2, 4], numbers);
    }

    [Fact]
    public void GivenTicketsWithTheSamePrice_WhenGetMostExpensiveTicketsIsInvoked_ThenAllOfThemAreReturned()
    {
        var flight = CreateFlight();
        flight.AddTicket(CreateTicket(1, 120m));
        flight.AddTicket(CreateTicket(2, 50m));
        flight.AddTicket(CreateTicket(3, 120m));

        var numbers = flight.GetMostExpensiveTickets().Select(t => t.TicketNumber);

        Assert.Equal([1, 3], numbers);
    }

    [Fact]
    public void GivenNoTickets_WhenGetCheapestTicketsIsInvoked_ThenEmptySequenceIsReturned()
    {
        var flight = CreateFlight();

        Assert.Empty(flight.GetCheapestTickets());
    }

    [Theory]
    [InlineData(20, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void WhenAreThereFreeSeatsIsInvoked_ThenCorrectResultIsReturned(int ticketCount, bool expected)
    {
        var flight = CreateFlight(ticketCount);

        Assert.Equal(expected, flight.AreThereFreeSeats());
    }

    [Theory]
    [InlineData(19, false)]
    [InlineData(20, true)]
    [InlineData(50, true)]
    public void WhenWillFlightTakePlaceIsInvoked_ThenCorrectResultIsReturned(int ticketCount, bool expected)
    {
        var flight = CreateFlight(ticketCount);

        Assert.Equal(expected, flight.WillFlightTakePlace());
    }

    [Fact]
    public void WhenGetBoardingGroupsIsInvoked_ThenAccurateGroupsAreReturned()
    {
        var flight = CreateFlight(30);

        var groupSizes = flight.GetBoardingGroups(4).Select(g => g.Count());

        Assert.Equal([8, 8, 8, 6], groupSizes);
    }

    [Fact]
    public void WhenGetPassengersForSecurityCheckIsInvoked_ThenEveryFifthPassengerIsReturned()
    {
        var flight = CreateFlight(30);

        var passengers = flight.GetPassengersForSecurityCheck();

        Assert.Equal(6, passengers.Distinct().Count());
        Assert.Equal(passengers.ToList(), passengers.ToList());
    }

    private Flight CreateFlight(int ticketCount = 0)
    {
        var flight = new Flight(1, "Sofia, Bulgaria", "Nis, Serbia", _departureTime, _departureTime.AddHours(1));

        for (int i = 0; i < ticketCount; i++)
        {
            flight.AddTicket(CreateTicket(i + 1, 50m));
        }

        return flight;
    }

    private static Ticket CreateTicket(int number, decimal price) =>
        new(number, number, "John Doe", "Economy class", price);
}
