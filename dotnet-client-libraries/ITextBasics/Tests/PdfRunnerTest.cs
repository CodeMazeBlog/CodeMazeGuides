using iText.Kernel.Pdf;
using ITextBasics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    internal class PdfRunnerTest
    {
        public (string Text, int Pages) DoTest(Action<string> action)
        {
            var tmpFileName = Path.GetTempFileName();

            try
            {
                // file exists
                Assert.IsTrue(File.Exists(tmpFileName));

                // is empty
                Assert.AreEqual(0, new FileInfo(tmpFileName).Length);

                action(tmpFileName);

                // file still exists
                Assert.IsTrue(File.Exists(tmpFileName));

                // is not empty
                Assert.IsTrue(new FileInfo(tmpFileName).Length > 0);

                using var reader = new PdfReader(tmpFileName);
                using var pdfDocument = new PdfDocument(reader);
                var pages = pdfDocument.GetNumberOfPages();

                return (PdfTextReader.ReadAllText(tmpFileName), pages);
            }
            finally
            {
                File.Delete(tmpFileName);
            }
        }
    }
}
