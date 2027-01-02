# HttpClient Series

This is the source code of the HttpClient series on Code Maze: one API, and a console client that grows from article to article.

| Part | Folder | Article |
|---|---|---|
| Start | [`Starter`](Starter) | The client before part 1 |
| 1 | [`FetchingData`](FetchingData) | [Fetching data with HttpClient](https://code-maze.com/fetching-data-with-httpclient-in-aspnetcore/) |
| 2 | [`PostPutDelete`](PostPutDelete) | [POST, PUT, and DELETE requests](https://code-maze.com/httpclient-example-aspnet-core-post-put-delete/) |
| 3 | [`PatchRequests`](PatchRequests) | [PATCH requests](https://code-maze.com/using-httpclient-to-send-http-patch-requests-in-asp-net-core/) |
| 4 | Source code on Patreon | [Streams](https://code-maze.com/using-streams-with-httpclient-to-improve-performance-and-memory-usage/) |
| 5 | [`CancellationTokens`](CancellationTokens) | [Canceling requests](https://code-maze.com/canceling-http-requests-in-asp-net-core-with-cancellationtoken/) |
| 6 | Source code on Patreon | [HttpClientFactory](https://code-maze.com/using-httpclientfactory-in-asp-net-core-applications/) |

Each folder contains the client from the previous folder plus the code of its own article.

## How to run it

You need the .NET 11 SDK. The API listens on `https://localhost:5001`, so trust the development certificate once:

```bash
dotnet dev-certs https --trust
```

Start the API:

```bash
dotnet run --project CompanyEmployees
```

Then start a client in a second terminal:

```bash
dotnet run --project FetchingData/CompanyEmployees.Client
```

The API keeps its data in memory and needs no database. Every restart brings back the same two companies and three employees.

`Program.cs` registers the service that the client runs, and the `Execute()` method of that service picks the calls. To try another example, change which lines are commented out.

## Tests

`CancellationTokens/CompanyEmployees.Client.Tests` starts the API in memory and runs every service of that client against it:

```bash
dotnet test
```
