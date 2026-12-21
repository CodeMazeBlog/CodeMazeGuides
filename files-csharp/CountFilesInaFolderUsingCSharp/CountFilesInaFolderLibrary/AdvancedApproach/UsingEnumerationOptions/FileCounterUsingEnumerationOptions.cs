namespace CountFilesInaFolderLibrary.AdvancedApproach.UsingEnumerationOptions;

public class FileCounterUsingEnumerationOptions
{
    public static int CountFilesInAllSubfolders(string directoryPath, string searchPattern = "*")
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.None
        };

        return Directory
            .EnumerateFiles(directoryPath, searchPattern, options)
            .Count();
    }
}
