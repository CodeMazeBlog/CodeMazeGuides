using System.Text.Json;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace Tests;

public class ClassAndMethodNamesTest
{
    [Fact]
    public void WhenWithClassAndMethodNamesIsUsed_ThenLogEventCarriesBothNames()
    {
        var sink = new ListSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();

        logger.WithClassAndMethodNames<ClassAndMethodNamesTest>().Information("Test message");

        var logEvent = Assert.Single(sink.Events);
        Assert.Equal(nameof(ClassAndMethodNamesTest), ((ScalarValue)logEvent.Properties["ClassName"]).Value);
        Assert.Equal(nameof(WhenWithClassAndMethodNamesIsUsed_ThenLogEventCarriesBothNames),
            ((ScalarValue)logEvent.Properties["MethodName"]).Value);
    }

    [Fact]
    public void WhenEventHasNamesAndException_ThenFormatterWritesThem()
    {
        var sink = new ListSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();

        logger.ForContext<ClassAndMethodNamesTest>()
            .WithClassAndMethodNames<ClassAndMethodNamesTest>()
            .Error(new InvalidOperationException("Test failure"), "Test message");

        var output = new StringWriter();
        new CustomJsonFormatter().Format(sink.Events[0], output);
        using var json = JsonDocument.Parse(output.ToString());

        Assert.Equal("Tests.ClassAndMethodNamesTest", json.RootElement.GetProperty("SourceContext").GetString());
        Assert.Equal(nameof(ClassAndMethodNamesTest), json.RootElement.GetProperty("ClassName").GetString());
        Assert.Contains("Test failure", json.RootElement.GetProperty("Exception").GetString());
    }

    private sealed class ListSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }
}
