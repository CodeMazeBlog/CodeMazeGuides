using CountFilesInaFolderLibrary.AdvancedApproach.UsingEnumerationOptions;
using CountFilesInaFolderLibrary.AdvancedApproach.UsingFileSystemEnumerable;
using CountFilesInaFolderLibrary.AdvancedApproach.UsingLINQWithDirectoryEnumerateFiles;
using CountFilesInaFolderLibrary.AdvancedApproach.UsingWinAPI;
using CountFilesInaFolderLibrary.BasicApproach;

var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
Directory.CreateDirectory(tempDirectory);

for (var i = 0; i < 1000; i++)
{
    File.Create(Path.Combine(tempDirectory, $"file{i}.txt")).Dispose();
}

Console.WriteLine($"File count using CountFilesUsingGetFiles method: {FileCounterUsingGetFiles.CountFilesUsingGetFiles(tempDirectory)}");
Console.WriteLine();

Console.WriteLine($"File count using CountFilesUsingLINQEnumerateFiles method: {FileCounterUsingLINQ.CountFilesUsingLINQEnumerateFiles(tempDirectory)}");
Console.WriteLine();

if (OperatingSystem.IsWindows())
{
    Console.WriteLine($"File count using CountFilesUsingWinAPI method: {FileCounterUsingWinAPI.CountFilesUsingWinAPI(tempDirectory)}");
    Console.WriteLine();
}

Console.WriteLine($"File count using CountFilesUsingFileSystemEnumerable method: {FileCounterUsingFileSystemEnumerable.CountFilesUsingFileSystemEnumerable(tempDirectory)}");
Console.WriteLine();

if (Directory.Exists(tempDirectory))
    Directory.Delete(tempDirectory, true);

// A small tree: two visible files and one hidden file at the top, one more file in a subfolder.
var treeDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
var subDirectory = Path.Combine(treeDirectory, "reports");
Directory.CreateDirectory(subDirectory);

File.Create(Path.Combine(treeDirectory, "notes.txt")).Dispose();
File.Create(Path.Combine(treeDirectory, "README")).Dispose();
File.Create(Path.Combine(subDirectory, "summary.txt")).Dispose();

var hiddenFile = Path.Combine(treeDirectory, ".settings");
File.Create(hiddenFile).Dispose();
if (OperatingSystem.IsWindows())
{
    File.SetAttributes(hiddenFile, FileAttributes.Hidden);
}

var allDirectories = Directory.EnumerateFiles(treeDirectory, "*", SearchOption.AllDirectories).Count();
var defaultOptions = Directory.EnumerateFiles(treeDirectory, "*", new EnumerationOptions { RecurseSubdirectories = true }).Count();
var allSubfolders = FileCounterUsingEnumerationOptions.CountFilesInAllSubfolders(treeDirectory);

Console.WriteLine($"SearchOption.AllDirectories: {allDirectories}");
Console.WriteLine($"EnumerationOptions with its defaults: {defaultOptions}");
Console.WriteLine($"CountFilesInAllSubfolders: {allSubfolders}");

Directory.Delete(treeDirectory, true);