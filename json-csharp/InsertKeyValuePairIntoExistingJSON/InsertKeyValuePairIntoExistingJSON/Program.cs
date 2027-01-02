using InsertKeyValuePairIntoExistingJSON;
using InsertKeyValuePairIntoExistingJSON.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json.Nodes;

var json = """
    {
        "FirstName": "Audrey",
        "LastName": "Spencer",
        "ContactDetails": {
            "Country": "Spain"
        }
    }
    """;

var parser = new Parser(json);

var jsonUpdated = parser.AddStringValue("UserName", "Audrey_Spencer72");
Console.WriteLine(jsonUpdated);

jsonUpdated = parser.AddObjectValue("AdditionalDetails",
    new AdditionalDetails { FullName = "Audrey Spencer", UserName = "Audrey_Spencer72" });
Console.WriteLine(jsonUpdated);

jsonUpdated = parser.InsertStringValue("ContactDetails", "Address", "4455 Landing Lane");
Console.WriteLine(jsonUpdated);

jsonUpdated = parser.InsertObjectValue("ContactDetails", "Address", new Address { Number = 123, Street = "Abc" });
Console.WriteLine(jsonUpdated);

var users = """[ { "FirstName": "Audrey" }, { "FirstName": "Marcus" } ]""";
Console.WriteLine(Parser.AddStringValueToEachObject(users, "Country", "Spain"));

jsonUpdated = parser.SetStringValue("LastName", "Hepworth");
Console.WriteLine(jsonUpdated);

var nodeParser = new NodeParser(json);

var nodeUpdated = nodeParser.AddStringValue("UserName", "Audrey_Spencer72");
Console.WriteLine(nodeUpdated);

nodeUpdated = nodeParser.InsertObjectValue("ContactDetails", "Address", new Address { Number = 123, Street = "Abc" });
Console.WriteLine(nodeUpdated);

var order = """{ "Customer": "Nora O'Brien", "Total": 19.90, "PlacedAt": "2026-01-05T10:30:00.000Z" }""";

var orderObject = JObject.Parse(order);
orderObject.Add("Status", "Paid");
Console.WriteLine(orderObject);

var orderNode = JsonNode.Parse(order)!.AsObject();
orderNode.Add("Status", "Paid");
Console.WriteLine(orderNode);

var settings = new JsonSerializerSettings
{
    DateParseHandling = DateParseHandling.None,
    FloatParseHandling = FloatParseHandling.Decimal
};

var untouchedOrder = JsonConvert.DeserializeObject<JObject>(order, settings)!;
untouchedOrder.Add("Status", "Paid");
Console.WriteLine(untouchedOrder);
