namespace CheckNumberInStringTests
{
    [TestClass]
    public class ExtractNumberTests
    {
        //-----------------RegEx Source Generators Method 
        [TestMethod]
        public void GivenStringWithNumbers_WhenUsingRegExMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and 105.85";

            var expectedNumber = "2,101.45,105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingRegEx(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithNegativeNumbers_WhenUsingRegExMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and -105.85";

            var expectedNumber = "2,101.45,-105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingRegEx(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithoutNumbers_WhenUsingRegExMethod_ThenReturnResultAreEqual()
        {
            var inputString = "This has no numbers";

            var expectedNumber = "";

            var actualNumber = ExtractNumber.ExtractNumberUsingRegEx(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        //-----------------Linq Method 
        [TestMethod]
        public void GivenStringWithNumbers_WhenUsingLinqMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and 105.85";

            var expectedNumber = "2,101.45,105.85";

            var actualNumber = ExtractNumber.ExtractNumbersUsingLinq(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithNegativeNumbers_WhenUsingLinqMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and -105.85";

            var expectedNumber = "2,101.45,-105.85";

            var actualNumber = ExtractNumber.ExtractNumbersUsingLinq(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithoutNumbers_WhenUsingLinqMethod_ThenReturnResultAreEqual()
        {
            var inputString = "This has no numbers";

            var expectedNumber = "";

            var actualNumber = ExtractNumber.ExtractNumbersUsingLinq(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        //-----------------StringBuilder Method 
        [TestMethod]
        public void GivenStringWithNumbers_WhenUsingStringBuilderAndCharIsDigitMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and 105.85";

            var expectedNumber = "2,101.45,105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingStringBuilder(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithNegativeNumbers_WhenUsingStringBuilderAndCharIsDigitMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and -105.85";

            var expectedNumber = "2,101.45,-105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingStringBuilder(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithoutNumbers_WhenUsingStringBuilderAndCharIsDigitMethod_ThenReturnResultAreEqual()
        {
            var inputString = "This has no numbers";

            var expectedNumber = "";

            var actualNumber = ExtractNumber.ExtractNumberUsingStringBuilder(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        //-----------------Span Method 
        [TestMethod]
        public void GivenStringWithNumbers_WhenUsingSpanMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and 105.85";

            var expectedNumber = "2,101.45,105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingSpan(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithNegativeNumbers_WhenUsingSpanMethod_ThenReturnResultAreEqual()
        {
            var inputString = "Revenue for last 2 years is 101.45 and -105.85";

            var expectedNumber = "2,101.45,-105.85";

            var actualNumber = ExtractNumber.ExtractNumberUsingSpan(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        [TestMethod]
        public void GivenStringWithoutNumbers_WhenUsingSpanMethod_ThenReturnResultAreEqual()
        {
            var inputString = "This has no numbers";

            var expectedNumber = "";

            var actualNumber = ExtractNumber.ExtractNumberUsingSpan(inputString);

            Assert.AreEqual(expectedNumber, actualNumber);
        }

        //-----------------All Methods
        [TestMethod]
        public void GivenSentenceEndingWithPeriod_WhenUsingAnyMethod_ThenAllReturnTheSameNumbers()
        {
            var inputString = "The price is $42.75 for two items and $18.50 for one item.";

            var expectedNumber = "42.75,18.5";

            Assert.AreEqual(expectedNumber, ExtractNumber.ExtractNumberUsingRegEx(inputString));
            Assert.AreEqual(expectedNumber, ExtractNumber.ExtractNumbersUsingLinq(inputString));
            Assert.AreEqual(expectedNumber, ExtractNumber.ExtractNumberUsingStringBuilder(inputString));
            Assert.AreEqual(expectedNumber, ExtractNumber.ExtractNumberUsingSpan(inputString));
        }

        [TestMethod]
        [DataRow("Price:$42.75,qty:3", "42.75,3", "42.75,3")]
        [DataRow("pages 10-20", "10,-20", "")]
        [DataRow("2024-04-14", "2024,-4,-14", "")]
        [DataRow("Version 1.2.3 and 4", "1.2,3,4", "4")]
        [DataRow("Order 1,250 units", "1,250", "1,250")]
        [DataRow("three \u0663 and 7", "7", "7")]
        public void GivenTrickyInput_WhenUsingEachMethod_ThenReturnsTheDocumentedNumbers(
            string inputString, string expectedRegEx, string expectedScan)
        {
            Assert.AreEqual(expectedRegEx, ExtractNumber.ExtractNumberUsingRegEx(inputString));
            Assert.AreEqual(expectedScan, ExtractNumber.ExtractNumbersUsingLinq(inputString));
            Assert.AreEqual(expectedScan, ExtractNumber.ExtractNumberUsingStringBuilder(inputString));
            Assert.AreEqual(expectedScan, ExtractNumber.ExtractNumberUsingSpan(inputString));
        }

        [TestMethod]
        public void GivenCommaDecimalCulture_WhenUsingRegExMethod_ThenParsesWithInvariantCulture()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");

                var actualNumber = ExtractNumber.ExtractNumberUsingRegEx("Revenue is 101.45 and -105.85");

                Assert.AreEqual(string.Join(",", 101.45, -105.85), actualNumber);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }
    }
}
