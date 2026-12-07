using ITextBasics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class HelloWorldTest
    {
        [TestMethod]
        public void GivenBasicPdfCommand_WhenRunning_ThenExpectHelloWorldOnOnePage()
        {
            var runner = new PdfRunnerTest();
            var (text, pages) = runner.DoTest(HelloWorld.CreateBasicPDF);

            Assert.AreEqual(1, pages);
            Assert.AreEqual("Hello World", text.Trim());
        }

        [TestMethod]
        public void GivenAdvancedHeaderPDFCommand_WhenRunning_ThenExpectHelloWorldOnOnePage()
        {
            var runner = new PdfRunnerTest();
            var (text, pages) = runner.DoTest(HelloWorld.CreateAdvancedHeaderPDF);

            Assert.AreEqual(1, pages);
            Assert.AreEqual("Hello World", text.Trim());
        }

        [TestMethod]
        public void GivenAdvancedMoreParagraphsPDFCommand_WhenRunning_ThenExpectAllLinesOnSeveralPages()
        {
            var runner = new PdfRunnerTest();
            var (text, pages) = runner.DoTest(HelloWorld.CreateAdvancedMoreParagraphsPDF);

            Assert.IsTrue(pages > 1);
            StringAssert.Contains(text, "1  : Hello World");
            StringAssert.Contains(text, "130: Hello World");
        }

        [TestMethod]
        public void GivenCreatePDFWithImageCommand_WhenRunning_ThenExpectHelloWorldOnOnePage()
        {
            var runner = new PdfRunnerTest();
            var (text, pages) = runner.DoTest(HelloWorld.CreatePDFWithImage);

            Assert.AreEqual(1, pages);
            Assert.AreEqual("Hello World", text.Trim());
        }
    }
}
