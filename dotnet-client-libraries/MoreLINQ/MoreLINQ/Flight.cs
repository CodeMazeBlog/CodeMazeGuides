using static MoreLinq.Extensions.AtMostExtension;
using static MoreLinq.Extensions.CountBetweenExtension;
using static MoreLinq.Extensions.MaximaExtension;
using static MoreLinq.Extensions.MinimaExtension;
using static MoreLinq.Extensions.TakeEveryExtension;

namespace ExpandingLINQwithMoreLINQ;

public class Flight
{
    private readonly int MinNumberOfTickets = 20;
    private readonly int MaxNumberOfTickets = 50;

    public int FlightNumber { get; set; }
    public string DepartureCity { get; set; }
    public string ArrivalCity { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public List<Ticket> Tickets { get; set; }

    public Flight(
        int flightNumber,
        string departureCity,
        string arrivalCity,
        DateTime departureTime,
        DateTime arrivalTime)
    {
        FlightNumber = flightNumber;
        DepartureCity = departureCity;
        ArrivalCity = arrivalCity;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        Tickets = new List<Ticket>();
    }

    public void AddTicket(Ticket ticket)
    {
        if (!AreThereFreeSeats())
        {
            Console.WriteLine("No free seats on the plane!");
        }
        else
        {
            Tickets.Add(ticket);
        }
    }

    public bool AreThereFreeSeats()
    {
        return Tickets.AtMost(MaxNumberOfTickets - 1);
    }

    public bool WillFlightTakePlace()
    {
        return Tickets.CountBetween(MinNumberOfTickets, MaxNumberOfTickets);
    }

    public IEnumerable<Ticket> GetCheapestTickets() =>
        Tickets.Minima(x => x.Price);

    public IEnumerable<Ticket> GetMostExpensiveTickets() =>
        Tickets.Maxima(x => x.Price);

    public IEnumerable<IEnumerable<Ticket>> GetBoardingGroups(int numberOfGroups)
    {
        var groupSize = (int)Math.Ceiling((double)Tickets.Count / numberOfGroups);

        return Tickets.Chunk(groupSize);
    }

    public IEnumerable<Ticket> GetPassengersForSecurityCheck()
    {
        var ticketsInRandomOrder = Tickets.Shuffle();

        return ticketsInRandomOrder.TakeEvery(5).ToList();
    }
}
