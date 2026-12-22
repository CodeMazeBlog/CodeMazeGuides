namespace CountFilesInaFolderTests;

public class FolderTreeUnitTests : IClassFixture<FolderTreeFixture>
{
    private readonly FolderTreeFixture _fixture;

    public FolderTreeUnitTests(FolderTreeFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void GivenFolderTree_WhenUsingSearchOptionAllDirectories_ThenHiddenFilesAreCounted()
    {
        var actualFileCount = Directory
            .EnumerateFiles(_fixture.RootDirectory, "*", SearchOption.AllDirectories)
            .Count();

        Assert.Equal(4, actualFileCount);
    }

    [Fact]
    public void GivenFolderTree_WhenUsingDefaultEnumerationOptions_ThenHiddenFilesAreSkipped()
    {
        var options = new EnumerationOptions { RecurseSubdirectories = true };

        var actualFileCount = Directory
            .EnumerateFiles(_fixture.RootDirectory, "*", options)
            .Count();

        Assert.Equal(3, actualFileCount);
    }

    [Fact]
    public void GivenFolderTree_WhenUsingCountFilesInAllSubfolders_ThenEveryFileIsCounted()
    {
        var actualFileCount = FileCounterUsingEnumerationOptions.CountFilesInAllSubfolders(_fixture.RootDirectory);

        Assert.Equal(4, actualFileCount);
    }

    [Fact]
    public void GivenFolderTree_WhenUsingCountFilesInAllSubfoldersWithPattern_ThenOnlyMatchingFilesAreCounted()
    {
        var actualFileCount = FileCounterUsingEnumerationOptions.CountFilesInAllSubfolders(_fixture.RootDirectory, "*.txt");

        Assert.Equal(2, actualFileCount);
    }

    [Fact]
    public void GivenFolderTree_WhenUsingWinAPIWithSubDirectories_ThenEveryFileIsCounted()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var actualFileCount = FileCounterUsingWinAPI.CountFilesUsingWinAPI(_fixture.RootDirectory, searchSubDirectories: true);

            Assert.Equal(4, actualFileCount);
        }
    }
}
