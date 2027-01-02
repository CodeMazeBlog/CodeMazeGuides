using log4net;
using log4net.Config;
using log4net.Repository.Hierarchy;

namespace Tests;

public class ConfigurationTests
{
    [Fact]
    public void GivenConfigFileInOutputFolder_WhenConfigured_ThenRootLoggerHasBothAppenders()
    {
        var repository = LogManager.CreateRepository("existing-file");
        var configPath = Path.Combine(AppContext.BaseDirectory, "log4net.config");

        XmlConfigurator.Configure(repository, new FileInfo(configPath));

        var appenderNames = ((Hierarchy)repository).Root.Appenders
            .Cast<log4net.Appender.IAppender>()
            .Select(appender => appender.Name);

        Assert.True(repository.Configured);
        Assert.Equal(["ConsoleAppender", "FileAppender"], appenderNames);

        repository.Shutdown();
    }

    [Fact]
    public void GivenMissingConfigFile_WhenConfigured_ThenNoExceptionAndRepositoryIsNotConfigured()
    {
        var repository = LogManager.CreateRepository("missing-file");
        var configPath = Path.Combine(AppContext.BaseDirectory, "missing.config");

        XmlConfigurator.Configure(repository, new FileInfo(configPath));

        Assert.False(repository.Configured);
    }
}
