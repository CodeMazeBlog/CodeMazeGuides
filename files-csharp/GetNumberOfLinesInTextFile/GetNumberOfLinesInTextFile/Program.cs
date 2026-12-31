using GetNumberOfLinesInTextFile;

const string FileName = "SmallFile.txt";

Console.WriteLine($"ReadAllLines: {FileHelper.CountLinesUsingReadAllLinesMethod(FileName)}");

Console.WriteLine($"StreamReader: {FileHelper.CountLinesUsingStreamReader(FileName)}");

Console.WriteLine($"ReadLines: {FileHelper.CountLinesUsingReadLinesMethod(FileName)}");

Console.WriteLine($"Non-blank lines: {FileHelper.CountNonBlankLines(FileName)}");

Console.WriteLine($"Buffer: {FileHelper.CountLinesUsingBuffer(FileName)}");
