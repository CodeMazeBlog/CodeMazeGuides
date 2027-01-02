using System.Diagnostics;
using NUnit.Framework;
using RunCodeInNewThreadConsoleApplication;

namespace RunCodeInNewThreadApplicationTests;

public class PdfValidatorTests
{
    [Test]
    public void ValidateFile_RunsWithADelay()
    {
        var validator = new PdfValidator(1) { Delay = 1 };
        var stopwatch = Stopwatch.StartNew();

        validator.ValidateFile();

        Assert.That(stopwatch.ElapsedMilliseconds, Is.GreaterThanOrEqualTo(900));
    }

    [Test]
    public void ValidateFile_DefaultDelayIsNoticeableByHuman()
    {
        var validator = new PdfValidator(1);

        Assert.That(validator.Delay, Is.InRange(1, 4));
    }

    [Test]
    public void ValidateFile_ReturnsTheInstanceNumberInTheResult()
    {
        var validator = new PdfValidator(7) { Delay = 0 };

        var result = validator.ValidateFile();

        Assert.That(result, Does.StartWith("File 7 valid:"));
    }
}
