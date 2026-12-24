namespace Patterns;

public abstract class Animal
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool Cloned { get; set; }
    public bool Clone { get; set; }

    public abstract Animal CreateClone();
}
