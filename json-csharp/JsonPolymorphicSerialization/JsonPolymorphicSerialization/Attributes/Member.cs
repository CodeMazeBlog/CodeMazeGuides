using System.Text.Json.Serialization;

namespace JsonPolymorphicSerialization.Attributes
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "MemberType")]
    [JsonDerivedType(typeof(Student), "Student")]
    [JsonDerivedType(typeof(Professor), "Professor")]
    public abstract class Member
    {
        public string? Name { get; set; }

        public DateTime BirthDate { get; set; }
    }
}
