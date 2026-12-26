using InsertKeyValuePairIntoExistingJSON;
using InsertKeyValuePairIntoExistingJSON.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KeyValuePaiIntoExistingJSONTests
{
    public class ParserTests
    {
        const string json = @"{
                                ""ContactDetails"": {
                                    ""Country"": ""Spain""
                                }
                              }";

        private readonly Parser _parser;

        public ParserTests() => _parser = new Parser(json);

        [Fact]
        public void WhenCallingAddStringValueMethod_ThenAddNewPropertyIntoExistingJson()
        {
            var result = _parser.AddStringValue("FirstName", "Sample");

            AssertJson(@"{ ""ContactDetails"": { ""Country"": ""Spain"" }, ""FirstName"": ""Sample"" }", result);
        }

        [Fact]
        public void WhenCallingAddStringValueMethodWithExistingKey_ThenThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _parser.AddStringValue("ContactDetails", "Sample"));
        }

        [Fact]
        public void WhenCallingAddObjectValueMethod_ThenAddNewObjectIntoExistingJson()
        {
            AdditionalDetails additionalDetails = new() { FullName = "Sample 1", UserName = "Sample 2" };

            var result = _parser.AddObjectValue("AdditionalDetails", additionalDetails);

            AssertJson(@"{
                ""ContactDetails"": { ""Country"": ""Spain"" },
                ""AdditionalDetails"": { ""FullName"": ""Sample 1"", ""UserName"": ""Sample 2"" }
            }", result);
        }

        [Fact]
        public void WhenCallingAddObjectValueMethodWithList_ThenThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _parser.AddObjectValue("Tags", new List<string> { "a", "b" }));
        }

        [Fact]
        public void WhenCallingInsertStringValueMethod_ThenInsertNewPropertyIntoExistingJson()
        {
            var result = _parser.InsertStringValue("ContactDetails", "City", "Madrid");

            AssertJson(@"{ ""ContactDetails"": { ""Country"": ""Spain"", ""City"": ""Madrid"" } }", result);
        }

        [Fact]
        public void WhenCallingInsertStringValueMethodWithMissingParent_ThenThrowNullReferenceException()
        {
            Assert.Throws<NullReferenceException>(() => _parser.InsertStringValue("Missing", "City", "Madrid"));
        }

        [Fact]
        public void WhenCallingInsertObjectValueMethod_ThenInsertNewObjectIntoExistingJson()
        {
            Address address = new() { Number = 123, Street = "Abc" };

            var result = _parser.InsertObjectValue("ContactDetails", "Address", address);

            AssertJson(@"{
                ""ContactDetails"": {
                    ""Country"": ""Spain"",
                    ""Address"": { ""Number"": 123, ""Street"": ""Abc"" }
                }
            }", result);
        }

        [Fact]
        public void WhenCallingSetStringValueMethodWithExistingKey_ThenReplaceValue()
        {
            var result = _parser.SetStringValue("ContactDetails", "Sample");

            AssertJson(@"{ ""ContactDetails"": ""Sample"" }", result);
        }

        [Fact]
        public void WhenCallingTryAddWithExistingKey_ThenKeepValue()
        {
            var jsonObject = JObject.Parse(json);

            var added = jsonObject.TryAdd("ContactDetails", "Sample");

            Assert.False(added);
            AssertJson(json, jsonObject);
        }

        [Fact]
        public void WhenCallingAddStringValueToEachObjectMethod_ThenAddPropertyToEveryObject()
        {
            var result = Parser.AddStringValueToEachObject(
                @"[ { ""FirstName"": ""Sample 1"" }, { ""FirstName"": ""Sample 2"" } ]", "Country", "Spain");

            AssertJson(@"[
                { ""FirstName"": ""Sample 1"", ""Country"": ""Spain"" },
                { ""FirstName"": ""Sample 2"", ""Country"": ""Spain"" }
            ]", result);
        }

        [Fact]
        public void WhenParsingWithDefaultSettings_ThenDateAndDecimalTextChange()
        {
            var result = JObject.Parse(@"{ ""Total"": 19.90, ""PlacedAt"": ""2026-01-05T10:30:00.000Z"" }");

            Assert.Equal(@"{""Total"":19.9,""PlacedAt"":""2026-01-05T10:30:00Z""}", result.ToString(Formatting.None));
        }

        [Fact]
        public void WhenParsingWithRawSettings_ThenDateAndDecimalTextStay()
        {
            var settings = new JsonSerializerSettings
            {
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal
            };

            var result = JsonConvert.DeserializeObject<JObject>(
                @"{ ""Total"": 19.90, ""PlacedAt"": ""2026-01-05T10:30:00.000Z"" }", settings)!;

            Assert.Equal(@"{""Total"":19.90,""PlacedAt"":""2026-01-05T10:30:00.000Z""}", result.ToString(Formatting.None));
        }

        private static void AssertJson(string expected, JToken actual) =>
            Assert.Equal(JToken.Parse(expected).ToString(), actual.ToString());
    }
}
