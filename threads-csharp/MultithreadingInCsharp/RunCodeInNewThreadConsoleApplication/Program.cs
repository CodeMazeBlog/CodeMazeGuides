using RunCodeInNewThreadConsoleApplication;

ThreadExamples.StartAndWait();
Console.WriteLine($"Is report.pdf a PDF: {ThreadExamples.HasPdfExtension("report.pdf")}");
ThreadExamples.StartInBackground().Join();
Console.WriteLine($"Caught: {ThreadExamples.CatchInsideTheThread()?.Message}");
Console.WriteLine($"Pages checked: {ThreadExamples.StopWithToken(TimeSpan.FromSeconds(1))}");
Console.WriteLine();

Console.WriteLine($"{ThreadInfo.Log()} Starting up PDF validations");

var tasks = new List<Task>();

for (int i = 0; i < 3; i++)
{
    //start the validation, then add its task to the list
    tasks.Add(ValidateAsync(i));
}

Console.WriteLine($"{ThreadInfo.Log()} Now waiting for results...");

//wait until all the tasks in the list are completed
await Task.WhenAll(tasks);

Console.WriteLine($"{ThreadInfo.Log()} All done.");

static async Task ValidateAsync(int instanceNumber)
{
    var result = await Task.Run(() => new PdfValidator(instanceNumber).ValidateFile());

    Console.WriteLine($"{ThreadInfo.Log()} Is Valid: {result}");
}
