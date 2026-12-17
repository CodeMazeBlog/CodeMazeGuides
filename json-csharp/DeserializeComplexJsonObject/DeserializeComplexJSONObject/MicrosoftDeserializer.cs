using DeserializeComplexJSONObject.POCO;
using System.Text.Json;

namespace DeserializeComplexJSONObject
{
    public class MicrosoftDeserializer
    {
        private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

        public Company? DeserializeUsingGenericSystemTextJson(string json)
        {
            var company = JsonSerializer.Deserialize<Company>(json, _options);

            return company;
        }

        public Company? DeserializeUsingSystemTextJson(string json)
        {
            var company = (Company?)JsonSerializer.Deserialize(json, typeof(Company), _options);

            return company;
        }
    }
}
