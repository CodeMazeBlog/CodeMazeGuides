using System.ComponentModel;
using System.Runtime.InteropServices;

namespace CountFilesInaFolderLibrary.AdvancedApproach.UsingWinAPI;

public class FileCounterUsingWinAPI
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr FindFirstFile(string lpFileName, out WIN32_FIND_DATA lpFindFileData);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool FindNextFile(IntPtr hFindFile, out WIN32_FIND_DATA lpFindFileData);
    [DllImport("kernel32.dll")]
    static extern bool FindClose(IntPtr hFindFile);

    public static int CountFilesUsingWinAPI(string directoryPath, bool searchSubDirectories = false)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException(directoryPath);

        const nint InvalidHandleValue = -1;

        var searchPattern = Path.Combine(directoryPath, "*");
        var handleFindFile = FindFirstFile(searchPattern, out var findData);

        if (handleFindFile == InvalidHandleValue)
            throw new Win32Exception(Marshal.GetLastPInvokeError());

        var fileCount = 0;

        try
        {
            do
            {
                var isDirectory = (findData.dwFileAttributes & FileAttributes.Directory) != 0;

                if (!isDirectory)
                {
                    fileCount++;
                }
                else if (searchSubDirectories && findData.cFileName is not ("." or ".."))
                {
                    var subDir = Path.Combine(directoryPath, findData.cFileName);
                    fileCount += CountFilesUsingWinAPI(subDir, true);
                }
            } while (FindNextFile(handleFindFile, out findData));
        }
        finally
        {
            FindClose(handleFindFile);
        }

        return fileCount;
    }
}