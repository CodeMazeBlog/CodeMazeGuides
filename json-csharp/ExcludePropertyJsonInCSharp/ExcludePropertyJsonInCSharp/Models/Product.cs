using System.Text.Json.Serialization;

namespace ExcludePropertyJsonInCSharp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Description { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int Stock { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string? Category { get; set; }
    }
}
