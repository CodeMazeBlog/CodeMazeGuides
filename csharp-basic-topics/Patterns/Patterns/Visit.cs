namespace Patterns;

public closed record Visit;
public record Checkup(string AnimalName) : Visit;
public record Vaccination(string AnimalName, string Vaccine) : Visit;
