using AppendValuesToQueryString;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AppendValuesToQueryStringUnitTests
{
    [TestClass]
    public class QueryStringHelperUnitTests
    {
        private const string Url = "https://test.com/Books?author=rowling&language=english#section1";
        private const string BaseApiUrl = "https://test.com/Books";

        Dictionary<string, string> queryParams = new()
        {
            {"genre", "mystery" },
            {"author", "Orwell" }
        };

        [TestMethod]
        public void WhenModifyQueryStringUsingParseQueryStringMethod_ThenCorrectApiUrlIsBuilt()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=Orwell&language=english&genre=mystery#section1";

            //Act
            var result = QueryStringHelper.CreateURLUsingParseQueryString(Url, queryParams);

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenModifyQueryStringUsingParseQueryMethod_ThenCorrectApiUrlIsBuilt()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=Orwell&language=english&genre=mystery#section1";

            //Act
            var result = QueryStringHelper.CreateURLUsingParseQuery(Url, queryParams);

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenAppendQueryStringUsingAddQueryStringMethod_ThenCorrectApiUrlIsBuilt()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=rowling&language=english&genre=fantasy#section1";

            //Act
            var result = QueryStringHelper.CreateURLUsingAddQueryString(Url, new Dictionary<string, string?> { { "genre", "fantasy" } });

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenAppendExistingKeyUsingAddQueryStringMethod_ThenKeyIsDuplicated()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=rowling&language=english&author=Orwell#section1";

            //Act
            var result = QueryStringHelper.CreateURLUsingAddQueryString(Url, new Dictionary<string, string?> { { "author", "Orwell" } });

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenModifyQueryStringManually_ThenCorrectApiUrlIsBuilt()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=Orwell&language=english&genre=mystery#section1";

            //Act
            var result = QueryStringHelper.CreateURL(Url, queryParams);

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenUrlHasFragmentButNoQuery_ThenEveryModifyMethodKeepsOneFragment()
        {
            //Arrange
            const string url = "https://test.com/Books#section1";
            var expectedApiUrl = $"{BaseApiUrl}?genre=mystery&author=Orwell#section1";

            //Act and Assert
            Assert.AreEqual(expectedApiUrl, QueryStringHelper.CreateURLUsingParseQueryString(url, queryParams));
            Assert.AreEqual(expectedApiUrl, QueryStringHelper.CreateURLUsingParseQuery(url, queryParams));
            Assert.AreEqual(expectedApiUrl, QueryStringHelper.CreateURL(url, queryParams));
        }

        [TestMethod]
        public void WhenExistingValueIsEncoded_ThenManualMethodDoesNotEncodeItTwice()
        {
            //Arrange
            const string url = "https://test.com/Books?author=j%20k%20rowling";
            var expectedApiUrl = $"{BaseApiUrl}?author=j+k+rowling&genre=fantasy";

            //Act
            var result = QueryStringHelper.CreateURL(url, new Dictionary<string, string> { { "genre", "fantasy" } });

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }

        [TestMethod]
        public void WhenKeyContainsSpace_ThenParseQueryStringMethodEncodesItOnce()
        {
            //Arrange
            var expectedApiUrl = $"{BaseApiUrl}?author=rowling&language=english&sort+by=title#section1";

            //Act
            var result = QueryStringHelper.CreateURLUsingParseQueryString(Url, new Dictionary<string, string> { { "sort by", "title" } });

            //Assert
            Assert.AreEqual(expectedApiUrl, result);
        }
    }
}