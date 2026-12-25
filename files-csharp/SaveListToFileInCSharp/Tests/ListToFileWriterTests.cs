namespace Tests;

[TestClass]
public class ListToFileWriterTests
{
    private const string _testFilePath = "CodeMazeAnimals.txt";

    [TestMethod]
    public void WhenWriteToFileWithStreamWriter_ThenFileShouldContainAllStrings()
    {
        // Arrange
        var animals = new List<string> { "cat", "dog", "bird" };
        var writer = new ListToFileWriter();

        // Act
        writer.WriteToFileWithStreamWriter(_testFilePath, animals);

        // Assert
        var lines = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(animals, lines);
    }

    [TestMethod]
    public async Task WhenWriteToFileWithStreamWriterAsync_ThenFileShouldContainAllStrings()
    {
        // Arrange
        var animals = new List<string> { "cat", "dog", "bird" };
        var writer = new ListToFileWriter();

        // Act
        await writer.WriteToFileWithStreamWriterAsync(_testFilePath, animals);

        // Assert
        var lines = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(animals, lines);
    }

    [TestMethod]
    public void WhenAppendToFileWithStreamWriter_ThenFileShouldContainAppendedStrings()
    {
        // Arrange
        var animals = new List<string> { "cat", "dog", "bird" };
        var newAnimals = new List<string> { "elephant", "lion", "koala" };
        var writer = new ListToFileWriter();

        // Act
        writer.WriteToFileWithStreamWriter(_testFilePath, animals);
        writer.AppendToFileWithStreamWriter(_testFilePath, newAnimals);

        // Assert
        string[] lines = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(animals.Concat(newAnimals).ToList(), lines);
    }

    [TestMethod]
    public void WhenWriteToFileWithFileClass_ThenFileShouldContainAllLines()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var animals = new List<string> { "cat", "dog", "bird" };

        // Act
        writer.WriteToFileWithFileClass(_testFilePath, animals);

        // Assert
        var fileContent = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(animals, fileContent);
    }

    [TestMethod]
    public async Task WhenWriteToFileWithFileClassAsync_ThenFileShouldContainAllLines()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var animals = new List<string> { "cat", "dog", "bird" };

        // Act
        await writer.WriteToFileWithFileClassAsync(_testFilePath, animals);

        // Assert
        var fileContent = await File.ReadAllLinesAsync(_testFilePath);
        CollectionAssert.AreEqual(animals, fileContent);
    }

    [TestMethod]
    public void WhenAppendToFileWithFileClass_ThenFileShouldContainAppendedLines()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var existingAnimals = new List<string> { "cat", "dog" };
        var newAnimals = new List<string> { "bird", "fish" };
        var expectedAnimals = existingAnimals.Concat(newAnimals).ToList();
        File.WriteAllLines(_testFilePath, existingAnimals);

        // Act
        writer.AppendToFileWithFileClass(_testFilePath, newAnimals);

        // Assert
        var fileContent = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(expectedAnimals, fileContent);
    }

    [TestMethod]
    public async Task WhenAppendToFileWithFileClassAsync_ThenFileShouldContainAppendedLines()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var existingAnimals = new List<string> { "cat", "dog" };
        var newAnimals = new List<string> { "bird", "fish" };
        var expectedAnimals = existingAnimals.Concat(newAnimals).ToList();
        await File.WriteAllLinesAsync(_testFilePath, existingAnimals);

        // Act
        await writer.AppendToFileWithFileClassAsync(_testFilePath, newAnimals);

        // Assert
        var fileContent = await File.ReadAllLinesAsync(_testFilePath);
        CollectionAssert.AreEqual(expectedAnimals, fileContent);
    }

    [TestMethod]
    public void WhenWriteObjectsToFile_ThenFileShouldContainOneFormattedLinePerObject()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var animals = new List<Animal> { new("Dog", 4), new("Cat", 2) };

        // Act
        writer.WriteObjectsToFile(_testFilePath, animals);

        // Assert
        var fileContent = File.ReadAllLines(_testFilePath);
        CollectionAssert.AreEqual(new[] { "Dog: 4", "Cat: 2" }, fileContent);
    }

    [TestMethod]
    public void WhenFolderIsMissing_ThenWriteToFileWithFileClassThrows()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var path = Path.Combine("MissingFolder", _testFilePath);

        // Act & Assert
        Assert.ThrowsExactly<DirectoryNotFoundException>(() => writer.WriteToFileWithFileClass(path, ["cat"]));
    }

    [TestMethod]
    public void WhenWriteToFileInFolder_ThenFolderIsCreatedAndFileContainsAllLines()
    {
        // Arrange
        var writer = new ListToFileWriter();
        var folder = Path.Combine("Reports", Guid.NewGuid().ToString());
        var animals = new List<string> { "cat", "dog" };

        // Act
        writer.WriteToFileInFolder(folder, _testFilePath, animals);

        // Assert
        var fileContent = File.ReadAllLines(Path.Combine(folder, _testFilePath));
        CollectionAssert.AreEqual(animals, fileContent);
    }

    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    public void WhenStreamWriterIsStillOpen_ThenSecondWriteThrows()
    {
        // Arrange
        var writer = new ListToFileWriter();
        using var sw = new StreamWriter(_testFilePath);

        // Act & Assert
        Assert.ThrowsExactly<IOException>(() => writer.WriteToFileWithFileClass(_testFilePath, ["cat"]));
    }
}