namespace GetListOfProperties.Entity;

public class Vehicle
{
    private string Vin { get; set; } = default!;
    protected int Wheels { get; set; }
    public string Model { get; set; } = default!;
}
