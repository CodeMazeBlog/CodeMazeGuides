namespace DeserializeJsonToPocoClass.POCO;

public class StrictCar
{
    public required string Make { get; set; }

    public required string Model { get; set; }

    public int Year { get; set; }

    public IEnumerable<string> Features { get; set; } = [];
}
