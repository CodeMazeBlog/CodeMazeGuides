using IDisposableObjects;

namespace TestIDisposableObjects
{
    [TestClass]
    public class UnitTest
    {
        private readonly FileManager _fileManager = new();
        private string _filePath = string.Empty;

        [TestInitialize]
        public void SetUp()
        {
            _filePath = Path.Combine(AppContext.BaseDirectory, $"{Guid.NewGuid()}.txt");
        }

        [TestCleanup]
        public void CleanUp()
        {
            File.Delete(_filePath);
        }

        [TestMethod]
        public void WhenIDisposablesNotManaged_ThenReturnsCorrectLength()
        {
            int expectedResults = 21;
            int actualResults = _fileManager.UnmanagedObjectFileManager();

            Assert.AreEqual(expectedResults, actualResults);
        }

        [TestMethod]
        public void WhenUsingusingStatement_ThenMethodReturnsCorrectLength()
        {
            int expectedResults = 21;
            int actualResults = _fileManager.UsingFileManager();

            Assert.AreEqual(expectedResults, actualResults);
        }

        [TestMethod]
        public void WhenUsingTryFinally_ThenMethodReturnsCorrectLength()
        {
            int expectedResults = 21;
            int actualResults = _fileManager.TryFinallyFileManager();

            Assert.AreEqual(expectedResults, actualResults);
        }

        [TestMethod]
        public void WhenUsingTryFinallyWithoutCatch_ThenMethodReturnsCorrectLength()
        {
            int expectedResults = 21;
            int actualResults = _fileManager.TryFinallyWithoutCatchFileManager();

            Assert.AreEqual(expectedResults, actualResults);
        }

        [TestMethod]
        public void WhenWriterIsNotDisposed_ThenTextIsNotInTheFile()
        {
            var writer = new StreamWriter(_filePath);
            writer.Write("Order received");

            Assert.AreEqual(0, new FileInfo(_filePath).Length);

            writer.Dispose();

            Assert.AreEqual(14, new FileInfo(_filePath).Length);
        }

        [TestMethod]
        public void WhenExceptionIsThrownInsideUsing_ThenWriterIsDisposedBeforeCatch()
        {
            var savedText = string.Empty;

            try
            {
                using var writer = new StreamWriter(_filePath);
                writer.Write("1 coffee");
                writer.Write(int.Parse("two teas"));
            }
            catch (FormatException)
            {
                savedText = File.ReadAllText(_filePath);
            }

            Assert.AreEqual("1 coffee", savedText);
        }

        [TestMethod]
        public async Task WhenUsingAwaitUsing_ThenTextIsInTheFile()
        {
            await using (var writer = new StreamWriter(_filePath))
            {
                await writer.WriteAsync("Monthly report");
            }

            Assert.AreEqual("Monthly report", await File.ReadAllTextAsync(_filePath));
        }
    }
}
