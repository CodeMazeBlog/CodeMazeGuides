namespace CountFilesInaFolderTests;

public class FolderTreeFixture : IDisposable
{
    public string RootDirectory { get; private set; }

    public FolderTreeFixture()
    {
        RootDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var subDirectory = Path.Combine(RootDirectory, "reports");
        Directory.CreateDirectory(subDirectory);

        File.Create(Path.Combine(RootDirectory, "notes.txt")).Dispose();
        File.Create(Path.Combine(RootDirectory, "README")).Dispose();
        File.Create(Path.Combine(subDirectory, "summary.txt")).Dispose();

        // Hidden on Windows through the attribute, hidden on Linux and macOS through the leading dot.
        var hiddenFile = Path.Combine(RootDirectory, ".settings");
        File.Create(hiddenFile).Dispose();
        if (OperatingSystem.IsWindows())
        {
            File.SetAttributes(hiddenFile, FileAttributes.Hidden);
        }
    }

    public void Dispose()
    {
        Directory.Delete(RootDirectory, true);
    }
}
