namespace Tests;

public class ContentValidationServiceTests
{
    [Theory]
    [InlineData("invoice.pdf", true)]
    [InlineData("INVOICE.PDF", true)]
    [InlineData("invoice.exe", false)]
    public void WhenCanUploadCalled_ThenOnlyPdfFilesAreAccepted(string fileName, bool expected)
    {
        // Arrange
        var service = new ContentValidationService();

        // Act
        var result = service.CanUpload(fileName);

        // Assert
        Assert.Equal(expected, result);
    }
}
