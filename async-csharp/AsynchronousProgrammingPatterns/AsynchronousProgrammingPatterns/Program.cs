using AsynchronousProgrammingPatterns;
using AsynchronousProgrammingPatterns.Providers;

new ApmFileReader().BeginReadAsync();

DelegateBeginInvokeHelper.InvokeAndPrintError();

EventBasedAsyncPatternHelper.FetchAndPrintUser(100);

await TaskBasedAsyncPatternHelper.FetchAndPrintUser(100);

await CancellationHelper.CancelLongRunningOperationAsync();

await using var stream = File.OpenRead("user.txt");
var buffer = new byte[1024];
var bytesRead = await stream.ReadTaskAsync(buffer);
Console.WriteLine($"Read {bytesRead} bytes");

var provider = new EapUserProvider();
var users = await Task.WhenAll(
    provider.GetUserTaskAsync(100), provider.GetUserTaskAsync(101));
Console.WriteLine($"{users[0].Name}, {users[1].Name}");

Console.ReadLine();
