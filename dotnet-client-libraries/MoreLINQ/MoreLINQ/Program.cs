using Bogus;
using ExpandingLINQwithMoreLINQ;

var faker = new Faker { Random = new Randomizer(1) };

var flight = new Flight(
    1,
    "Rome, Italy",
    "Paris, France",
    DateTime.UtcNow,
    DateTime.UtcNow.AddHours(1));

for (int i = 0; i < 30; i++)
{
    flight.AddTicket(GetBogusTicket(faker, i + 1));
}

var cheapestTickets = flight.GetCheapestTickets().ToList();
Console.WriteLine($"Cheapest ticket costs: {cheapestTickets.First().Price}.");
Console.WriteLine($"{cheapestTickets.Count} such ticket/s sold.");

var mostExpensiveTickets = flight.GetMostExpensiveTickets().ToList();
Console.WriteLine($"Most expensive ticket costs: {mostExpensiveTickets.First().Price}.");
Console.WriteLine($"{mostExpensiveTickets.Count} such ticket/s sold.");

var boardingGroups = flight.GetBoardingGroups(4);
Console.WriteLine($"We have {boardingGroups.Count()} boarding groups.");

var passengersForSecurityCheck = flight.GetPassengersForSecurityCheck();
Console.WriteLine($"We have {passengersForSecurityCheck.Count()} passengers for security check.");

var willTakePlace = flight.WillFlightTakePlace();
Console.WriteLine(willTakePlace);

var areThereFreeSeats = flight.AreThereFreeSeats();
Console.WriteLine(areThereFreeSeats);

static Ticket GetBogusTicket(Faker faker, int number) => new(
    number,
    number,
    faker.Name.FullName(),
    faker.PickRandom("First class", "Business class", "Economy class"),
    faker.PickRandom(50m, 80m, 120m));
