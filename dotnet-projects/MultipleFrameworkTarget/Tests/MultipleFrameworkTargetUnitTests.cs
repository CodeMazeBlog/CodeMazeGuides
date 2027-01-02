namespace Tests
{
    [TestClass]
    public class MultipleFrameworkTargetUnitTests
    {
        [TestMethod]
        public void WhenProgramRuns_ThenGreetingMatchesTargetFramework()
        {
#if NET11_0
            var expected = ".NET 11 - Hello from the STS release of .NET!";
#elif NET10_0
            var expected = ".NET 10 - Hello from the LTS release of .NET!";
#endif

            var originalOutput = Console.Out;
            using var output = new StringWriter();
            Console.SetOut(output);

            try
            {
                typeof(TextChecker).Assembly.EntryPoint!.Invoke(null, null);
            }
            finally
            {
                Console.SetOut(originalOutput);
            }

            var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            CollectionAssert.AreEqual(new[] { expected, "Hello, World!" }, lines);
        }

        [TestMethod]
        [DataRow("Hello, World!", true)]
        [DataRow("Hello\tWorld", true)]
        [DataRow("Hello", false)]
        [DataRow("", false)]
        public void WhenTextIsChecked_ThenWhiteSpaceIsReportedOnEveryTarget(string text, bool expected)
        {
            var result = TextChecker.HasWhiteSpace(text);

            Assert.AreEqual(expected, result);
        }
    }
}