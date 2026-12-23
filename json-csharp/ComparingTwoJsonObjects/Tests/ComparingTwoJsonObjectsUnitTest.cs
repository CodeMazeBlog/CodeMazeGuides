using System.Text.Json.Nodes;
using ComparingTwoJsonObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tests
{
    public class ComparingTwoJsonObjectsUnitTest
    {
        private readonly JsonComparison _jsonComparison;

        public ComparingTwoJsonObjectsUnitTest()
        {
            _jsonComparison = new JsonComparison();
        }

        [Theory]
        [InlineData("Plain Objects Result", "The plain JSON objects are equal")]
        [InlineData("Nested Objects Result", "The plain and nested JSON objects are not equal")]
        public void WhenJsonNodeDeepEqualsIsUsed_ThenCompareObjectsAndPopulateDictionary(string key, string expectedValue)
        {
            var result = _jsonComparison.CompareJsonObjectsUsingJsonNode();

            Assert.Equal(expectedValue, result[key]);
        }

        [Theory]
        [InlineData("Plain Objects Result", "The plain JSON objects are equal")]
        [InlineData("Nested Objects Result", "The plain and nested JSON objects are not equal")]
        public void WhenJTokenDeepEqualsIsUsed_ThenCompareObjectsAndPopulateDictionary(string key, string expectedValue)
        {
            var result = _jsonComparison.CompareJsonObjectsUsingDeepEquals();

            Assert.Equal(expectedValue, result[key]);
        }

        [Theory]
        [InlineData("Plain Objects Result", "The plain JSON objects are equal")]
        [InlineData("Nested Objects Result", "The plain and nested JSON objects are not equal")]
        public void WhenComparingDeserializedObjects_ThenCompareObjectsAndPopulateDictionary(string key, string expectedValue)
        {
            var result = _jsonComparison.CompareDeserializedJsonObjects();

            Assert.Equal(expectedValue, result[key]);
        }

        [Theory]
        [InlineData("Plain Objects Result", "The plain JSON objects are equal")]
        [InlineData("Nested Objects Result", "The plain and nested JSON objects are not equal")]
        public void WhenUsingLinqForComparison_ThenCompareObjectsAndPopulateDictionary(string key, string expectedValue)
        {
            var result = _jsonComparison.CompareJsonObjectsUsingLinq();

            Assert.Equal(expectedValue, result[key]);
        }

        [Fact]
        public void WhenCarsHaveEqualPrices_ThenCarsAreEqual()
        {
            var car1 = JsonConvert.DeserializeObject<Car>(_jsonComparison.NestedJsonString);
            var car2 = JsonConvert.DeserializeObject<Car>(_jsonComparison.NestedJsonString);

            Assert.Equal(car1, car2);
            Assert.Equal(car1!.GetHashCode(), car2!.GetHashCode());
        }

        [Fact]
        public void WhenCarRecordsHaveEqualPrices_ThenRecordsAreEqual()
        {
            var car1 = JsonConvert.DeserializeObject<CarRecord>(_jsonComparison.NestedJsonString);
            var car2 = JsonConvert.DeserializeObject<CarRecord>(_jsonComparison.NestedJsonString);

            Assert.Equal(car1, car2);
        }

        [Fact]
        public void WhenOneObjectHasAnExtraProperty_ThenLinqComparisonIsFalseInBothDirections()
        {
            var plain = JObject.Parse(_jsonComparison.PlainJsonString);
            var nested = JObject.Parse(_jsonComparison.NestedJsonString);

            Assert.False(JsonComparison.HaveSameProperties(plain, nested));
            Assert.False(JsonComparison.HaveSameProperties(nested, plain));
        }

        [Fact]
        public void WhenNestedObjectsMatch_ThenLinqComparisonIsTrue()
        {
            var first = JObject.Parse(_jsonComparison.NestedJsonString);
            var second = JObject.Parse(_jsonComparison.NestedJsonString);

            Assert.True(JsonComparison.HaveSameProperties(first, second));
        }

        [Theory]
        [InlineData("""{ "a": 1, "b": { "c": 2 } }""", """{ "b": { "c": 2.0 }, "a": 1 }""", "")]
        [InlineData("""{ "a": 1, "b": { "c": 2 } }""", """{ "a": 1, "b": { "c": 3 }, "d": 4 }""", "$.b.c,$.d")]
        [InlineData("""{ "a": null }""", "{}", "$.a")]
        [InlineData("{}", """{ "a": null }""", "$.a")]
        [InlineData("""{ "a": [1, 2] }""", """{ "a": [2, 1] }""", "$.a")]
        [InlineData("""{ "a": { "b": 1 } }""", """{ "a": 1 }""", "$.a")]
        [InlineData("[1]", "[2]", "$")]
        [InlineData("null", "null", "")]
        public void WhenFindingDifferences_ThenReturnPathsThatDiffer(string first, string second, string expectedPaths)
        {
            var paths = JsonDifferenceFinder.FindDifferences(JsonNode.Parse(first), JsonNode.Parse(second));

            Assert.Equal(expectedPaths, string.Join(",", paths));
        }
    }
}
