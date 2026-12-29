namespace ExpandingLINQwithMoreLINQ.Tests;

public class TicketTests
{
    [Fact]
    public void GivenValidParameters_WhenConstructorIsInvoked_ThenValidTicketIsReturned()
    {
        var ticket = new Ticket(1, 12, "John Doe", "First class", 99.99m);

        Assert.Equal(1, ticket.TicketNumber);
        Assert.Equal(12, ticket.SeatNumber);
        Assert.Equal("John Doe", ticket.PassengerName);
        Assert.Equal("First class", ticket.TicketClass);
        Assert.Equal(99.99m, ticket.Price);
    }
}
