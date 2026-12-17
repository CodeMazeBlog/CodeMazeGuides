using Flurl;
using Flurl.Http;
using FlurlExamples.Constants;
using FlurlExamples.Model;

namespace FlurlExamples;

public class FlurlRequestHandler : IRequestHandler
{
    private readonly string? _githubToken;

    public FlurlRequestHandler()
    {
        // keep secrets in environment variables, never in code or a public repo
        _githubToken = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
    }

    public async Task<List<Repository>> GetPublicRepositories(string user)
    {
        var result = await RequestConstants.BaseUrl
            .AppendPathSegments("users", user, "repos")
            .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
            .GetJsonAsync<List<Repository>>();

        return result;
    }

    public async Task<List<Repository>> GetRepositories()
    {
        var result = await RequestConstants.BaseUrl
            .AppendPathSegments("user", "repos")
            .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
            .WithOAuthBearerToken(_githubToken)
            .GetJsonAsync<List<Repository>>();

        return result;
    }

    public async Task<Repository> CreateRepository(string user, string repository)
    {
        var repo = new Repository
        {
            Name = repository,
            FullName = $"{user}/{repository}",
            Description = "Generic description",
            Private = false
        };

        var result = await RequestConstants.BaseUrl
            .AppendPathSegments("user", "repos")
            .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
            .WithOAuthBearerToken(_githubToken)
            .PostJsonAsync(repo)
            .ReceiveJson<Repository>();

        return result;
    }

    public async Task<Repository> EditRepository(string user, string repository)
    {
        var repo = new Repository
        {
            Name = repository,
            FullName = $"{user}/{repository}",
            Description = "Modified repository",
            Private = false
        };

        var result = await RequestConstants.BaseUrl
            .AppendPathSegments("repos", user, repository)
            .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
            .WithOAuthBearerToken(_githubToken)
            .PatchJsonAsync(repo)
            .ReceiveJson<Repository>();

        return result;
    }

    public async Task<IFlurlResponse> DeleteRepository(string user, string repository)
    {
        var result = await RequestConstants.BaseUrl
            .AppendPathSegments("repos", user, repository)
            .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
            .WithOAuthBearerToken(_githubToken)
            .DeleteAsync();

        return result;
    }
}
