using System.IO.Compression;
using ZipFilesInNet;

namespace Tests
{
    [TestClass]
    public class EntryNameTest
    {
        private string _tempFolder = string.Empty;
        private string _zipFile = string.Empty;

        [TestInitialize]
        public void Initialize()
        {
            _tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            _zipFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".zip");
            ZipFile.ExtractToDirectory("multi-folder.zip", _tempFolder);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Directory.Delete(_tempFolder, true);
            File.Delete(_zipFile);
        }

        [TestMethod]
        public void GivenNestedFolder_WhenZippingFileByFile_ThenEntryNamesUseForwardSlashes()
        {
            new CreateZipFiles().CreateZipFromFolderUsingAlgorithm(_zipFile, _tempFolder);

            using var archive = ZipFile.OpenRead(_zipFile);

            Assert.IsTrue(archive.Entries.Any(e => e.FullName.Contains('/')));
            Assert.IsFalse(archive.Entries.Any(e => e.FullName.Contains('\\')));
        }
    }
}
