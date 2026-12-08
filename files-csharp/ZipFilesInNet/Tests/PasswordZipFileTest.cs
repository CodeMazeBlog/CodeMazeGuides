using System.IO.Compression;
using ZipFilesInNet;

namespace Tests
{
    [TestClass]
    public class PasswordZipFileTest
    {
        private string _zipFile = string.Empty;
        private string _tempFolder = string.Empty;

        [TestInitialize]
        public void Initialize()
        {
            _zipFile = "password-test.zip";
            _tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            File.Delete(_zipFile);
        }

        [TestCleanup]
        public void Cleanup()
        {
            File.Delete(_zipFile);
            if (Directory.Exists(_tempFolder))
                Directory.Delete(_tempFolder, true);
        }

        [TestMethod]
        public void GivenPassword_WhenCreatingZipFile_ThenEntryIsEncryptedAndReadableWithPassword()
        {
            var zip = new PasswordZipFiles();
            zip.CreatePasswordProtectedZipFile(_zipFile, "P@ssw0rd");

            using (var archive = ZipFile.OpenRead(_zipFile))
            {
                var entry = archive.GetEntry("hello.txt")!;
                Assert.IsTrue(entry.IsEncrypted);
                Assert.AreEqual(ZipEncryptionMethod.Aes256, entry.EncryptionMethod);
                Assert.ThrowsExactly<InvalidDataException>(() => entry.Open());
            }

            Assert.AreEqual("Hello world!", zip.ReadPasswordProtectedEntry(_zipFile, "P@ssw0rd").Trim());
        }

        [TestMethod]
        public void GivenWrongPassword_WhenReadingEntry_ThenInvalidDataExceptionIsThrown()
        {
            var zip = new PasswordZipFiles();
            zip.CreatePasswordProtectedZipFile(_zipFile, "P@ssw0rd");

            Assert.ThrowsExactly<InvalidDataException>(() => zip.ReadPasswordProtectedEntry(_zipFile, "wrong"));
        }

        [TestMethod]
        public void GivenPassword_WhenExtractingZipFile_ThenFileIsWritten()
        {
            var zip = new PasswordZipFiles();
            zip.CreatePasswordProtectedZipFile(_zipFile, "P@ssw0rd");

            zip.ExtractPasswordProtectedZipFile(_zipFile, _tempFolder, "P@ssw0rd");

            Assert.AreEqual("Hello world!", File.ReadAllText(Path.Combine(_tempFolder, "hello.txt")).Trim());
        }
    }
}
