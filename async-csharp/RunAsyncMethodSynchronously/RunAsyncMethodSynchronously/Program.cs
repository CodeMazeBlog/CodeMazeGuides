using RunAsyncMethodSynchronously;

var service = new PersonService();
var timeout = TimeSpan.FromSeconds(2);

Console.WriteLine($"Blocking on the context: completed = {service.WaitOnSingleThread(useTaskRun: false, timeout)}");
Console.WriteLine($"Blocking through Task.Run: completed = {service.WaitOnSingleThread(useTaskRun: true, timeout)}");