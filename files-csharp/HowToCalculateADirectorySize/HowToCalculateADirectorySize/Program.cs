using HowToCalculateADirectorySize;

var reports = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Reports"));
var archive = reports.CreateSubdirectory("Archive");

File.WriteAllBytes(Path.Combine(reports.FullName, "january.bin"), new byte[1000]);
File.WriteAllBytes(Path.Combine(archive.FullName, "december.bin"), new byte[500]);

Console.WriteLine($"Enumeration: {DirectorySizeCalculator.GetSizeWithEnumeration(reports)} bytes");

Console.WriteLine($"Recursion: {DirectorySizeCalculator.GetSizeWithRecursion(reports)} bytes");
Console.WriteLine($"Iteration: {DirectorySizeCalculator.GetSizeByIteration(reports.FullName)} bytes");
Console.WriteLine($"Parallel: {DirectorySizeCalculator.GetSizeByParallelProcessing(reports)} bytes");
Console.WriteLine($"Top folder only: {DirectorySizeCalculator.GetSizeByParallelProcessing(reports, SearchOption.TopDirectoryOnly)} bytes");
