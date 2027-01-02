using WhatsNewInCSharp10;
using Xunit;

namespace Tests;

public class WhatsNewInCSharpTest
{
    [Fact]
    public void WhenMazeIsCreatedWithParameterlessConstructor_ThenPropertiesAreInitialized()
    {
        // When
        var maze = new Maze();

        // Then
        Assert.Equal(10, maze.Size);
        Assert.Equal("Code Maze", maze.Name);
    }

    [Fact]
    public void WhenMazeIsDefaultOrArrayElement_ThenConstructorAndInitializerAreSkipped()
    {
        // When
        var defaultMaze = default(Maze);
        var mazes = new Maze[3];

        // Then
        Assert.Equal(0, defaultMaze.Size);
        Assert.Null(defaultMaze.Name);
        Assert.Equal(0, mazes[0].Size);
    }

    [Fact]
    public void GivenTwoPositionsWithSameValues_WhenOneIsChanged_ThenTheyAreNoLongerEqual()
    {
        // Given
        var start = new Position(0, 0);
        var sameStart = new Position(0, 0);
        Assert.Equal(sameStart, start);

        // When
        start.Row = 5;

        // Then
        Assert.NotEqual(sameStart, start);
    }

    [Fact]
    public void GivenCustomInterpolatedStringHandler_WhenStringIsFormatted_ThenCustomFormatIsApplied()
    {
        // Given
        var attribute = "not awesome";
        CustomInterpolatedStringHandler builder = $"Code maze is {attribute}.";

        // When
        var processedString = builder.GetFormattedText();

        // Then
        Assert.Equal("Code maze is awesome.", processedString);
    }

    [Fact]
    public void GivenArticleAndCodeMazeArticleWithSameAuthorAndTitle_WhenTheyAreRepresentedAsString_ThenTheirRepresentationIsEqual()
    {
        // Given
        var article = new Article("Author", "Title");
        var codeMazeArticle = new CodeMazeArticle("Author", "Title", "Comment");

        // When
        var articleStringRepresentation = article.ToString();
        var codeMazeArticleStringRepresentation = codeMazeArticle.ToString();

        // Then
        Assert.Equal(articleStringRepresentation, codeMazeArticleStringRepresentation);
    }
}
