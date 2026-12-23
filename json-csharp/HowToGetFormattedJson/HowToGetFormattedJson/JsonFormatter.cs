using System.Text.Json;

namespace HowToGetFormattedJson
{
    public static class JsonFormatter
    {
        private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

        private static readonly JsonSerializerOptions FourSpaces = new()
        {
            WriteIndented = true,
            IndentCharacter = ' ',
            IndentSize = 4
        };

        public static string Format(string json)
        {
            using var document = JsonDocument.Parse(json);

            return JsonSerializer.Serialize(document, Indented);
        }

        public static string FormatWithFourSpaces(string json)
        {
            using var document = JsonDocument.Parse(json);

            return JsonSerializer.Serialize(document, FourSpaces);
        }
    }
}
