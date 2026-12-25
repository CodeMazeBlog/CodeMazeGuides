namespace WhatsNewInCSharp10;

public struct Maze
{
    // Parameterless constructor
    public Maze()
    {
        Name = "Code Maze";
    }

    public string Name { get; set; }

    // Initialization of the property at its declaration
    public int Size { get; set; } = 10;
}
