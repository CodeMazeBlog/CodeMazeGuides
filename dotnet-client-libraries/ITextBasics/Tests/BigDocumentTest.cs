using ITextBasics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class BigDocumentTest
    {
        [TestMethod]
        public void GivenCreateCommand_WhenRunning_ThenExpectMultiPageDocument()
        {
            var runner = new PdfRunnerTest();
            var (text, pages) = runner.DoTest(BigDocument.Create);

            Assert.IsTrue(pages > 1);
            StringAssert.Contains(text, "Lorem ipsum dolor");
            Assert.IsFalse(text.Contains("laborum.Lorem"));
        }
    }
}
