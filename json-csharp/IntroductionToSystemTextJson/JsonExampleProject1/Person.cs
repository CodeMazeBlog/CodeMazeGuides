namespace JsonExampleProject1;

public class Person
{
    public string Name { get; set; } = string.Empty;

    public int? Age { get; set; }

    public string StateOfOrigin { get; set; } = string.Empty;

    public List<Pet> Pets { get; set; } = [];
}
