namespace DifferentWaysToOverwriteAFile.Examples;

public static class FileOverwriter
{
    public static void CopyOver(string sourcePath, string destinationPath)
    {
        File.Copy(sourcePath, destinationPath, overwrite: true);
    }

    public static void MoveOver(string sourcePath, string destinationPath)
    {
        File.Move(sourcePath, destinationPath, overwrite: true);
    }

    public static void ReplaceWithBackup(string sourcePath, string destinationPath, string backupPath)
    {
        File.Replace(sourcePath, destinationPath, backupPath);
    }
}
