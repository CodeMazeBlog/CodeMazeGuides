using System.IO.Compression;
using ZipFilesInNet;

namespace Tests
{
    [TestClass]
    public class ZipSlipTest
    {
        private string _workFolder = string.Empty;
        private string _zipFile = string.Empty;

        [TestInitialize]
        public void Initialize()
        {
            _workFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_workFolder);
            _zipFile = Path.Combine(_workFolder, "evil.zip");

            using var archive = ZipFile.Open(_zipFile, ZipArchiveMode.Create);
            var entry = archive.CreateEntry("../outside.txt");
            using var writer = new StreamWriter(entry.Open());
            writer.Write("escaped");
        }

        [TestCleanup]
        public void Cleanup() => Directory.Delete(_workFolder, true);

        [TestMethod]
        public void GivenEntryOutsideTarget_WhenUsingExtractToDirectory_ThenIOExceptionIsThrown()
        {
            Assert.ThrowsExactly<IOException>(() =>
                ZipFile.ExtractToDirectory(_zipFile, Path.Combine(_workFolder, "target")));

            Assert.IsFalse(File.Exists(Path.Combine(_workFolder, "outside.txt")));
        }

        [TestMethod]
        public void GivenEntryOutsideTarget_WhenUsingOurAlgorithm_ThenIOExceptionIsThrown()
        {
            var read = new ReadZipFiles();

            Assert.ThrowsExactly<IOException>(() =>
                read.ExtractAllFilesToFolderUsingAlgorithm(_zipFile, Path.Combine(_workFolder, "target")));

            Assert.IsFalse(File.Exists(Path.Combine(_workFolder, "outside.txt")));
        }

        [TestMethod]
        public void GivenValidZipFile_WhenUsingOurAlgorithm_ThenAllFilesAreExtracted()
        {
            var target = Path.Combine(_workFolder, "valid");
            var read = new ReadZipFiles();

            read.ExtractAllFilesToFolderUsingAlgorithm("multi-folder.zip", target);

            Assert.AreEqual(6, Directory.GetFiles(target, "*", SearchOption.AllDirectories).Length);
        }
    }
}
