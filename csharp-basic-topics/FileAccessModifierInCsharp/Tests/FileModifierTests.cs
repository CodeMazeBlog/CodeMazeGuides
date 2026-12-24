namespace Tests;

public class FileModifierTests
{
    [Fact]
    public void WhenTwoFilesDeclareLogger_ThenAssemblyHoldsTwoDistinctTypes()
    {
        // Arrange
        var assembly = typeof(ContentUploadService).Assembly;

        // Act
        var loggers = assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Logger"))
            .ToList();

        // Assert
        Assert.Equal(2, loggers.Count);
        Assert.NotEqual(loggers[0].Name, loggers[1].Name);
        Assert.DoesNotContain(loggers, type => type.IsPublic);
    }

    [Fact]
    public void WhenWeAskForLoggerByItsSourceName_ThenNoTypeIsFound()
    {
        // Arrange
        var assembly = typeof(ContentUploadService).Assembly;

        // Act
        var logger = assembly.GetType("FileAccessModifierInCsharp.Logger");

        // Assert
        Assert.Null(logger);
    }
}
