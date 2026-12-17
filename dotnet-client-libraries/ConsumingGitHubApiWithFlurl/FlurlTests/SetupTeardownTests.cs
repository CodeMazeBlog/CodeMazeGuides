using Flurl.Http.Testing;
using FlurlExamples;

namespace FlurlTests;

[TestClass]
public class SetupTeardownTests
{
    private HttpTest _httpTest = null!;

    [TestInitialize]
    public void CreateHttpTest()
    {
        _httpTest = new HttpTest();
    }

    [TestCleanup]
    public void DisposeHttpTest()
    {
        _httpTest.Dispose();
    }

    [TestMethod]
    public async Task DeleteRepository_ShouldSendTheUserAgentHeader()
    {
        // Flurl is in test mode
        var flurlRequestHandler = new FlurlRequestHandler();

        await flurlRequestHandler.DeleteRepository("CodeMazeBlog", "Test");

        _httpTest.ShouldHaveMadeACall()
            .WithHeader("User-Agent", "Flurl");
    }
}
