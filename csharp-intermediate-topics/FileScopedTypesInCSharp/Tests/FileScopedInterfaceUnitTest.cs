using FileScopedTypesInCSharp;

namespace Tests;

public class FileScopedInterfaceUnitTest
{
    [Fact]
    public void GivenPublicRendererWithFileScopedInterface_WhenRender_ThenOutputMatch()
    {
        // Arrange
        var renderer = new Renderer();

        // Act
        var actualOutput = renderer.Render();

        // Assert
        Assert.Equal("Rendering through a file scoped interface", actualOutput);
    }
}
