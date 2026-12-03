using Flurl;
using Flurl.Http;
using Flurl.Http.Testing;
using FlurlExamples;
using FlurlExamples.Constants;
using FlurlExamples.Model;

namespace FlurlTests;

[TestClass]
public class Tests
{
    [TestMethod]
    public async Task GetRepositories_ShouldHaveBeenCalled_Once()
    {
        using var httpTest = new HttpTest();
        var flurlRequestHandler = new FlurlRequestHandler();

        await flurlRequestHandler.GetRepositories();

        httpTest.ShouldHaveCalled(Url.Combine(RequestConstants.BaseUrl, "user", "repos"))
            .WithVerb(HttpMethod.Get)
            .Times(1);
    }

    [TestMethod]
    public async Task CreateRepository_ShouldHaveBeenCalled_Once()
    {
        using var httpTest = new HttpTest();
        var flurlRequestHandler = new FlurlRequestHandler();

        await flurlRequestHandler.CreateRepository("CodeMazeBlog", "Test");

        httpTest.ShouldHaveCalled(Url.Combine(RequestConstants.BaseUrl, "user", "repos"))
            .WithVerb(HttpMethod.Post)
            .Times(1);
    }

    [TestMethod]
    public async Task EditRepository_ShouldHaveBeenCalled_Once()
    {
        using var httpTest = new HttpTest();
        var flurlRequestHandler = new FlurlRequestHandler();

        await flurlRequestHandler.EditRepository("CodeMazeBlog", "Test");

        httpTest.ShouldHaveCalled(Url.Combine(RequestConstants.BaseUrl, "repos", "CodeMazeBlog", "Test"))
            .WithVerb(HttpMethod.Patch)
            .Times(1);
    }

    [TestMethod]
    public async Task DeleteRepository_ShouldHaveBeenCalled_Once()
    {
        using var httpTest = new HttpTest();
        var flurlRequestHandler = new FlurlRequestHandler();

        await flurlRequestHandler.DeleteRepository("CodeMazeBlog", "Test");

        httpTest.ShouldHaveCalled(Url.Combine(RequestConstants.BaseUrl, "repos", "CodeMazeBlog", "Test"))
            .WithVerb(HttpMethod.Delete)
            .Times(1);
    }

    [TestMethod]
    public async Task GetRepositories_ShouldReadGitHubFieldNames()
    {
        using var httpTest = new HttpTest();
        httpTest.RespondWithJson(new[]
        {
            new { name = "flurl-examples", full_name = "CodeMazeBlog/flurl-examples", @private = false }
        });
        var flurlRequestHandler = new FlurlRequestHandler();

        var repositories = await flurlRequestHandler.GetRepositories();

        Assert.AreEqual("CodeMazeBlog/flurl-examples", repositories[0].FullName);
    }

    [TestMethod]
    public async Task CreateRepository_WhenNameIsTaken_ShouldThrowFlurlHttpException()
    {
        using var httpTest = new HttpTest();
        httpTest.RespondWithJson(new { message = "Repository creation failed." }, 422);
        var flurlRequestHandler = new FlurlRequestHandler();

        var ex = await Assert.ThrowsExactlyAsync<FlurlHttpException>(
            () => flurlRequestHandler.CreateRepository("CodeMazeBlog", "Test"));

        var error = await ex.GetResponseJsonAsync<GitHubError>();
        Assert.AreEqual(422, ex.StatusCode);
        Assert.AreEqual("Repository creation failed.", error.Message);
        Console.WriteLine(ex.Message);
    }
}
