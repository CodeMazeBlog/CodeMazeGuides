using NUnit.Framework;
using RunCodeInNewThreadConsoleApplication;

namespace RunCodeInNewThreadApplicationTests;

public class ThreadExamplesTests
{
    [TestCase("report.pdf", true)]
    [TestCase("report.PDF", true)]
    [TestCase("report.docx", false)]
    public void HasPdfExtension_ReturnsTheResultOfTheThread(string fileName, bool expected)
    {
        var isPdf = ThreadExamples.HasPdfExtension(fileName);

        Assert.That(isPdf, Is.EqualTo(expected));
    }

    [Test]
    public void StartInBackground_StartsABackgroundThread()
    {
        var thread = ThreadExamples.StartInBackground();

        Assert.That(thread.IsBackground, Is.True);
        Assert.That(thread.Join(TimeSpan.FromSeconds(10)), Is.True);
    }

    [Test]
    public void CatchInsideTheThread_ReturnsTheException()
    {
        var error = ThreadExamples.CatchInsideTheThread();

        Assert.That(error, Is.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void StopWithToken_StopsTheThread()
    {
        var checkedPages = ThreadExamples.StopWithToken(TimeSpan.FromMilliseconds(300));

        Assert.That(checkedPages, Is.GreaterThanOrEqualTo(1));
    }
}
