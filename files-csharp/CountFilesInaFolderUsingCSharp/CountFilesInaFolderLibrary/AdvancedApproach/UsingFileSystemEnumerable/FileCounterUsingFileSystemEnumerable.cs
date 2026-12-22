using System.IO.Enumeration;

namespace CountFilesInaFolderLibrary.AdvancedApproach.UsingFileSystemEnumerable;

public class FileCounterUsingFileSystemEnumerable
{
    public static int CountFilesUsingFileSystemEnumerable(string directoryPath)
    {
        var options = new EnumerationOptions { AttributesToSkip = FileAttributes.None };

        var files = new FileSystemEnumerable<bool>(
            directoryPath,
            (ref FileSystemEntry entry) => true,
            options)
        {
            ShouldIncludePredicate = (ref FileSystemEntry entry) => !entry.IsDirectory
        };

        return files.Count();
    }
}
