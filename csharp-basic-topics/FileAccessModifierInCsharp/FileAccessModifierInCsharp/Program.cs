using FileAccessModifierInCsharp;

var datetime = new DateTime(2026, 12, 24, 9, 30, 0);

Console.WriteLine(ContentUploadService.GetMessage(datetime, 1));
Console.WriteLine(ContentDownloadService.GetMessage(datetime, 2));

var loggers = typeof(ContentUploadService).Assembly
    .GetTypes()
    .Where(type => type.Name.EndsWith("Logger"));

foreach (var logger in loggers)
{
    Console.WriteLine(logger.Name);
}
