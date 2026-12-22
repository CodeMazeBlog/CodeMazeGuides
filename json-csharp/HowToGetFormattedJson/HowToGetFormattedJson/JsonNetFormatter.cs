using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HowToGetFormattedJson
{
    public static class JsonNetFormatter
    {
        public static string Format(string json)
        {
            return JToken.Parse(json).ToString(Formatting.Indented);
        }

        public static string FormatKeepingValues(string json)
        {
            using var reader = new JsonTextReader(new StringReader(json))
            {
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal
            };

            return JToken.ReadFrom(reader).ToString(Formatting.Indented);
        }

        public static string FormatWithFourSpaces(string json)
        {
            using var output = new StringWriter();
            using var writer = new JsonTextWriter(output)
            {
                Formatting = Formatting.Indented,
                IndentChar = ' ',
                Indentation = 4
            };

            JToken.Parse(json).WriteTo(writer);

            return output.ToString();
        }
    }
}
