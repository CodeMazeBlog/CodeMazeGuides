using Flurl.Http;
using FlurlExamples.Model;

namespace FlurlExamples;

public interface IRequestHandler
{
    Task<List<Repository>> GetPublicRepositories(string user);
    Task<List<Repository>> GetRepositories();
    Task<Repository> CreateRepository(string user, string repository);
    Task<Repository> EditRepository(string user, string repository);
    Task<IFlurlResponse> DeleteRepository(string user, string repository);
}
