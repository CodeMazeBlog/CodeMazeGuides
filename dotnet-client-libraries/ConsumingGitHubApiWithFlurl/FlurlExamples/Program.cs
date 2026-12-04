using Flurl.Http;
using FlurlExamples;
using FlurlExamples.Model;

Console.WriteLine("Flurl examples.");
Console.WriteLine();

var flurlRequestHandler = new FlurlRequestHandler();

// no token needed: public repositories of any user or organization
var publicRepositories = await flurlRequestHandler.GetPublicRepositories("CodeMazeBlog");
Console.WriteLine($"Public repositories of CodeMazeBlog on the first page: {publicRepositories.Count}");
Console.WriteLine();

if (Environment.GetEnvironmentVariable("GITHUB_TOKEN") is null)
{
    Console.WriteLine("Set GITHUB_TOKEN to list, create, edit and delete your own repositories.");
    return;
}

var repositories = await flurlRequestHandler.GetRepositories();

Console.WriteLine($"Number of repositories {repositories.Count}");
Console.WriteLine();
foreach (var repository in repositories)
{
    Console.WriteLine(new string('-', 96));
    WriteInColor("Repository", ConsoleColor.Green);
    WriteResult(repository);
}
Console.WriteLine();

try
{
    var newRepository = await flurlRequestHandler.CreateRepository("CodeMazeBlog", "Test-Repository");
    Console.WriteLine($"Repository created: {newRepository.FullName}");
}
catch (FlurlHttpException ex)
{
    // the repository already exists
    // for an error of unknown shape, read await ex.GetResponseStringAsync() instead
    var error = await ex.GetResponseJsonAsync<GitHubError>();
    Console.WriteLine(ex.Message);
    Console.WriteLine(error.Message);
}
Console.WriteLine();

var editedRepository = await flurlRequestHandler.EditRepository("CodeMazeBlog", "Test-Repository");
WriteInColor("Repository edited", ConsoleColor.Green);
WriteResult(editedRepository);
Console.WriteLine();

var deleteRepoResult = await flurlRequestHandler.DeleteRepository("CodeMazeBlog", "Test-Repository");
WriteInColor($"Repository deleted, status code: {deleteRepoResult.StatusCode}", ConsoleColor.Green);
Console.WriteLine();

static void WriteInColor(string message, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void WriteResult(Repository repository)
{
    Console.WriteLine($"Name: {repository.Name}");
    Console.WriteLine($"Full name: {repository.FullName}");
    Console.WriteLine($"Description: {repository.Description ?? "None"}");
    Console.WriteLine($"Url: {repository.Url}");
    Console.WriteLine($"Private: {repository.Private}");
}
