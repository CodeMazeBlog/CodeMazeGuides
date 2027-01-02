using IDisposableObjects;

FileManager fileManager = new();
Console.WriteLine(fileManager.UnmanagedObjectFileManager());

var ordersPath = Path.Combine(AppContext.BaseDirectory, "orders.txt");
var ordersWriter = new StreamWriter(ordersPath);

ordersWriter.Write("Order received");
Console.WriteLine($"Before Dispose: {new FileInfo(ordersPath).Length} bytes");

ordersWriter.Dispose();
Console.WriteLine($"After Dispose: {new FileInfo(ordersPath).Length} bytes");

Console.WriteLine(fileManager.UsingFileManager());

var notePath = Path.Combine(AppContext.BaseDirectory, "note.txt");

using (var noteWriter = new StreamWriter(notePath))
{
    noteWriter.Write("Read me right away");
}

Console.WriteLine(File.ReadAllText(notePath));

Console.WriteLine(fileManager.TryFinallyFileManager());

Console.WriteLine(fileManager.TryFinallyWithoutCatchFileManager());

var reportPath = Path.Combine(AppContext.BaseDirectory, "report.txt");

await using (var reportWriter = new StreamWriter(reportPath))
{
    await reportWriter.WriteAsync("Monthly report");
}

Console.WriteLine(await File.ReadAllTextAsync(reportPath));

var receiptPath = Path.Combine(AppContext.BaseDirectory, "receipt.txt");

try
{
    using var receiptWriter = new StreamWriter(receiptPath);
    receiptWriter.Write("1 coffee");
    receiptWriter.Write(int.Parse("two teas"));
}
catch (FormatException)
{
    Console.WriteLine($"Saved before the error: {File.ReadAllText(receiptPath)}");
}
