using System.Text.Json.Serialization;

namespace JsonPolymorphicSerialization.ClosedHierarchy
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "MemberType",
        InferClosedTypePolymorphism = true)]
    public closed class Member
    {
        public string? Name { get; set; }

        public DateTime BirthDate { get; set; }
    }
}
