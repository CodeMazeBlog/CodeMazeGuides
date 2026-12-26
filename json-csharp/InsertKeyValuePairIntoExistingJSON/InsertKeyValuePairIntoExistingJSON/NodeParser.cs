using System.Text.Json;
using System.Text.Json.Nodes;

namespace InsertKeyValuePairIntoExistingJSON
{
    public class NodeParser
    {
        private readonly string _json;

        public NodeParser(string json)
        {
            _json = json;
        }

        public JsonObject AddStringValue(string propertyName, string value)
        {
            var json = JsonNode.Parse(_json)!.AsObject();
            json.Add(propertyName, value);

            return json;
        }

        public JsonObject InsertObjectValue(string existingProperty, string newProperty, object value)
        {
            var json = JsonNode.Parse(_json)!.AsObject();
            json[existingProperty]![newProperty] = JsonSerializer.SerializeToNode(value);

            return json;
        }
    }
}
