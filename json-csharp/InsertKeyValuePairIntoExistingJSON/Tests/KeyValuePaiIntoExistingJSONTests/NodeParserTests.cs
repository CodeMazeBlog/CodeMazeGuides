using System.Text.Json.Nodes;
using InsertKeyValuePairIntoExistingJSON;
using InsertKeyValuePairIntoExistingJSON.Model;

namespace KeyValuePaiIntoExistingJSONTests
{
    public class NodeParserTests
    {
        const string json = @"{""ContactDetails"":{""Country"":""Spain""}}";

        private readonly NodeParser _parser = new(json);

        [Fact]
        public void WhenCallingAddStringValueMethod_ThenAddNewPropertyIntoExistingJson()
        {
            var result = _parser.AddStringValue("FirstName", "Sample");

            Assert.Equal(@"{""ContactDetails"":{""Country"":""Spain""},""FirstName"":""Sample""}", result.ToJsonString());
        }

        [Fact]
        public void WhenCallingAddStringValueMethodWithExistingKey_ThenThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _parser.AddStringValue("ContactDetails", "Sample"));
        }

        [Fact]
        public void WhenCallingInsertObjectValueMethod_ThenInsertNewObjectIntoExistingJson()
        {
            var result = _parser.InsertObjectValue("ContactDetails", "Address", new Address { Number = 123, Street = "Abc" });

            Assert.Equal(
                @"{""ContactDetails"":{""Country"":""Spain"",""Address"":{""Number"":123,""Street"":""Abc""}}}",
                result.ToJsonString());
        }

        [Fact]
        public void WhenAddingToParsedNode_ThenNumbersAndDatesStayAndApostropheIsEscaped()
        {
            var node = JsonNode.Parse(@"{""Customer"":""O'Brien"",""Total"":19.90,""PlacedAt"":""2026-01-05T10:30:00.000Z""}")!.AsObject();

            node.Add("Status", "Paid");

            Assert.Equal(
                @"{""Customer"":""O\u0027Brien"",""Total"":19.90,""PlacedAt"":""2026-01-05T10:30:00.000Z"",""Status"":""Paid""}",
                node.ToJsonString());
        }
    }
}
