using App;

MemoryUseCases.CreateMemoryFromArray();
MemoryUseCases.StackDataNeedsAnArray();
await MemoryUseCases.ProcessMemoryAsync(new[] { 1, 2, 3 });
MemoryUseCases.StringAsMemoryExtensionMethod();
MemoryUseCases.UseMemoryOwner();
await MemoryUseCases.ProcessFileAsync("./File.txt");
