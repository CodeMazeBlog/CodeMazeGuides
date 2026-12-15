using System.Text.Json;
using Json.Schema;
using JsonValidators.Abstracts;

namespace JsonValidators;

public class JsonSchemaUseCase : IJsonValidator
{
    private readonly JsonSchema _desiredJsonSchema = new JsonSchemaBuilder()
        .Type(SchemaValueType.Object)
        .Properties(
            ("name", new JsonSchemaBuilder()
                .Type(SchemaValueType.String)
                .MinLength(10)
            ),
            ("age", new JsonSchemaBuilder()
                .Type(SchemaValueType.Integer)
            )
        )
        .Required("name", "age");

    public bool IsValid(string jsonString)
    {
        try
        {
            using var jsonDocument = JsonDocument.Parse(jsonString);
            var evaluationResults = _desiredJsonSchema.Evaluate(jsonDocument.RootElement);

            return evaluationResults.IsValid;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
