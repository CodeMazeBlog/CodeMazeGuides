namespace DifferentWaysToOverwriteAFile.Test;

public class OverwriteWithAnotherFileTests
{
    private const string SourcePath = "new-content.txt";
    private const string DestinationPath = "target.txt";
    private const string BackupPath = "target.bak";

    [SetUp]
    public void Setup()
    {
        File.WriteAllText(DestinationPath, "Hello, World!");
        File.WriteAllText(SourcePath, "Hello, Code Maze!");
    }

    [Test]
    public void GivenFileCopyWithOverwrite_ThenDestinationIsReplacedAndSourceStays()
    {
        FileOverwriter.CopyOver(SourcePath, DestinationPath);

        Assert.That(File.ReadAllText(DestinationPath), Is.EqualTo("Hello, Code Maze!"));
        Assert.That(File.Exists(SourcePath), Is.True);
    }

    [Test]
    public void GivenFileCopyWithoutOverwrite_ThenItThrowsIOException()
    {
        Assert.That(() => File.Copy(SourcePath, DestinationPath), Throws.TypeOf<IOException>());
    }

    [Test]
    public void GivenFileMoveWithOverwrite_ThenDestinationIsReplacedAndSourceIsGone()
    {
        FileOverwriter.MoveOver(SourcePath, DestinationPath);

        Assert.That(File.ReadAllText(DestinationPath), Is.EqualTo("Hello, Code Maze!"));
        Assert.That(File.Exists(SourcePath), Is.False);
    }

    [Test]
    public void GivenFileReplace_ThenDestinationIsReplacedAndOldContentIsBackedUp()
    {
        FileOverwriter.ReplaceWithBackup(SourcePath, DestinationPath, BackupPath);

        Assert.That(File.ReadAllText(DestinationPath), Is.EqualTo("Hello, Code Maze!"));
        Assert.That(File.ReadAllText(BackupPath), Is.EqualTo("Hello, World!"));
        Assert.That(File.Exists(SourcePath), Is.False);
    }

    [Test]
    public void GivenFileModeOpenOrCreate_ThenOldBytesRemainAfterAShorterWrite()
    {
        using (var fileStream = new FileStream(DestinationPath, FileMode.OpenOrCreate, FileAccess.Write))
        {
            fileStream.Write("Hi!"u8);
        }

        Assert.That(File.ReadAllText(DestinationPath), Is.EqualTo("Hi!lo, World!"));
    }

    [Test]
    public void GivenFileModeTruncate_ThenTheWholeFileIsOverwritten()
    {
        using (var fileStream = new FileStream(DestinationPath, FileMode.Truncate, FileAccess.Write))
        {
            fileStream.Write("Hi!"u8);
        }

        Assert.That(File.ReadAllText(DestinationPath), Is.EqualTo("Hi!"));
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(SourcePath);
        File.Delete(DestinationPath);
        File.Delete(BackupPath);
    }
}
