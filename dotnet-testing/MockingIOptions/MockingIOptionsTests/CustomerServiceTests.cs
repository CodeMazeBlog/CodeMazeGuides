using Microsoft.Extensions.Options;
using MockingIOptions.Configuration;
using MockingIOptions.Services;
using Moq;

namespace MockingIOptionsTests;

public class CustomerServiceTests
{
    private DatabaseConfiguration _configData;

    [SetUp]
    public void Setup()
    {
        _configData = new DatabaseConfiguration { ConnectionString = "TestConnectionString" };
    }

    [Test]
    public void WhenMockingIOptionsWithMoq_ThenCorrectConnectionStringIsReturned()
    {
        var configMock = new Mock<IOptions<DatabaseConfiguration>>();
        configMock.Setup(x => x.Value).Returns(_configData);

        var sut = new CustomerService(configMock.Object);
        var result = sut.GetConnectionString();

        Assert.That(result, Is.EqualTo("TestConnectionString"));
    }

    [Test]
    public void WhenMockingIOptionsWithOptionsWrapper_ThenCorrectConnectionStringIsReturned()
    {
        var configWrapper = new OptionsWrapper<DatabaseConfiguration>(_configData);

        var sut = new CustomerService(configWrapper);
        var result = sut.GetConnectionString();

        Assert.That(result, Is.EqualTo("TestConnectionString"));
    }

    [Test]
    public void WhenMockingIOptionsWithOptionsHelper_ThenCorrectConnectionStringIsReturned()
    {
        var configWrapperUsingHelper = Options.Create(_configData);

        var sut = new CustomerService(configWrapperUsingHelper);
        var result = sut.GetConnectionString();

        Assert.That(result, Is.EqualTo("TestConnectionString"));
    }

    [Test]
    public void WhenMockingIOptionsSnapshot_ThenCorrectConnectionStringIsReturned()
    {
        var snapshotMock = new Mock<IOptionsSnapshot<DatabaseConfiguration>>();
        snapshotMock.Setup(x => x.Value).Returns(_configData);

        var sut = new CustomerService(snapshotMock.Object);
        var result = sut.GetConnectionString();

        Assert.That(result, Is.EqualTo("TestConnectionString"));
    }

    [Test]
    public void WhenMonitoredOptionsChange_ThenNewConnectionStringIsReturned()
    {
        var monitorMock = new Mock<IOptionsMonitor<DatabaseConfiguration>>();
        monitorMock.Setup(x => x.CurrentValue).Returns(() => _configData);

        var sut = new OrderService(monitorMock.Object);
        var before = sut.GetConnectionString();

        _configData = new DatabaseConfiguration { ConnectionString = "ChangedConnectionString" };
        var after = sut.GetConnectionString();

        Assert.That(before, Is.EqualTo("TestConnectionString"));
        Assert.That(after, Is.EqualTo("ChangedConnectionString"));
    }
}