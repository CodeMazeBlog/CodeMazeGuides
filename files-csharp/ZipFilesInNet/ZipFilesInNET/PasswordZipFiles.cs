using System.IO.Compression;

namespace ZipFilesInNet
{
    public class PasswordZipFiles
    {
        public void CreatePasswordProtectedZipFile(string zipFileName, string password)
        {
            using var archive = ZipFile.Open(zipFileName, ZipArchiveMode.Create);

            var entry = archive.CreateEntry("hello.txt", password, ZipEncryptionMethod.Aes256);

            using var writer = new StreamWriter(entry.Open());
            writer.WriteLine("Hello world!");
        }

        public string ReadPasswordProtectedEntry(string zipFileName, string password)
        {
            using var archive = ZipFile.OpenRead(zipFileName);

            var entry = archive.GetEntry("hello.txt")!;

            using var reader = new StreamReader(entry.Open(password));
            return reader.ReadToEnd();
        }

        public void ExtractPasswordProtectedZipFile(string zipFileName, string destinationFolder, string password) =>
            ZipFile.ExtractToDirectory(zipFileName, destinationFolder, new ZipExtractionOptions
            {
                Password = password.AsMemory(),
                OverwriteFiles = true
            });
    }
}
