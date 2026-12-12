using Newtonsoft.Json;

namespace ExcludePropertyJsonInCSharp.Models
{
    public class ProductNewtonsoft
    {
        public int Id { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? Description { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int Stock { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public string? Category { get; set; }
    }
}
