namespace FileScopedTypesInCSharp;

file interface IRenderer
{
    string Render();
}

public class Renderer : IRenderer
{
    public string Render() => "Rendering through a file scoped interface";
}
