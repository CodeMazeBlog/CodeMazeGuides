namespace HowToGetFormattedJson.Tests
{
    public class JsonFormatterTests
    {
        private const string Json = """{"weight":32.50,"nextVisit":"2027-03-15T09:30:00.000Z"}""";

        private const string Formatted = """
            {
              "weight": 32.50,
              "nextVisit": "2027-03-15T09:30:00.000Z"
            }
            """;

        private const string FormattedWithFourSpaces = """
            {
                "name": "Rex"
            }
            """;

        [Fact]
        public void GivenAJsonString_WhenFormatIsInvoked_ThenValuesStayTheSame()
        {
            Assert.Equal(Formatted, JsonFormatter.Format(Json), ignoreLineEndingDifferences: true);
        }

        [Fact]
        public void GivenAJsonString_WhenJsonNetFormatIsInvoked_ThenDateAndNumberAreRewritten()
        {
            var result = JsonNetFormatter.Format(Json);

            Assert.Contains("\"weight\": 32.5,", result);
            Assert.Contains("\"2027-03-15T09:30:00Z\"", result);
        }

        [Fact]
        public void GivenAJsonString_WhenFormatKeepingValuesIsInvoked_ThenValuesStayTheSame()
        {
            Assert.Equal(Formatted, JsonNetFormatter.FormatKeepingValues(Json), ignoreLineEndingDifferences: true);
        }

        [Fact]
        public void GivenAJsonString_WhenFormatWithFourSpacesIsInvoked_ThenBothLibrariesReturnTheSameText()
        {
            const string json = """{"name":"Rex"}""";

            Assert.Equal(FormattedWithFourSpaces, JsonFormatter.FormatWithFourSpaces(json), ignoreLineEndingDifferences: true);
            Assert.Equal(FormattedWithFourSpaces, JsonNetFormatter.FormatWithFourSpaces(json), ignoreLineEndingDifferences: true);
        }
    }
}
